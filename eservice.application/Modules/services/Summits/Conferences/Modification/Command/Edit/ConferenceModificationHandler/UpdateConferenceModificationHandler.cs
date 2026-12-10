using System.Data;
using AutoMapper;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Summit.Conferences.Modification;
using core.Entities.Services.Summit.Conferences.New;
using Core.Exceptions;
using core.Models.Services;
using core.Models.Services.Summit.Conferences.Modification;
using core.Models.services.Summit.Modification;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Steps;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Helpers;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using Services.Error;
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceModificationHandler;

public class UpdateConferenceModificationHandler(
    IGenericRepository<ConferenceModification> conferenceModificationRepository,
    IGenericRepository<ConferenceModificationHall> conferenceModificationHallRepository,
    IGenericRepository<Conference> conferenceRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IStatusRepository statusRepository,
    IServiceRepository serviceRepository,
    IGenericRepository<EnumValue> enumRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IWorkflowService workflowService,
    IUserProfileRepository userProfileRepository,
    ISchedulerFactory schedulerFactory,
    IMapper mapper,
    IServicesCalenderModificationService servicesCalenderModificationService
) : IRequestHandler<UpdateConferenceModificationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken
        );

        // Fetch entities
        var conferenceModification = await GetConferenceModificationAsync(request, cancellationToken);
        var conference = (
            await conferenceRepository.FindByConditionAsync(x => x.Id == conferenceModification.FKConferenceId)
        ).FirstOrDefault();
        var inbox = await GetInboxAsync(request, cancellationToken);

        // Fetch lookup data
        var lookupData = await FetchLookupDataAsync(request, cancellationToken);

        // Update entities using extension methods
        inbox.UpdateFromModel(conference, lookupData, userContext.ProfileId.Value);

        conferenceModification.UpdateFromModel(request.ConcatedModels, userContext.ProfileId.Value);

        // Update halls collection
        await UpdateHallsAsync(conferenceModification, request, cancellationToken);

        conferenceModificationRepository.Update(conferenceModification);

        inbox.Visible = true;

        // Save and commit
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        // The portal calendar is switched off for modification requests.
        // مستندات روزنامة البوابة الإلكترونية المرفقة مع طلب التعديل بعد استكمال المتطلبات
        // await servicesCalenderModificationService.SaveModificationDocsAsync(
        //     inbox,
        //     request.ConcatedModels.Declaration?.AddedToElectronicPortalCalendar,
        //     request.ConcatedModels.Declaration?.CalenderDocs,
        //     cancellationToken
        // );

        //Send workflow notification after transaction
        await SendToWorkflowAsync(inbox, cancellationToken);

        #region change flowable variables
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsDateChanged,
            conferenceModification.IsDateChanged,
            cancellationToken
        );
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsPlaceChanged,
            conferenceModification.IsPlaceChanged,
            cancellationToken
        );
        #endregion

        #region cron job
        await ApplicationInboxRequestResubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber, ExternalMessage = request.ConcatedModels.Note?.ExternalMessage }
        );
        #endregion

        #region response
        var applicant = await userProfileRepository.GetUserNamesAsync(userContext.ProfileId.Value, cancellationToken);
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        result.FullNameAr = applicant.FullNameAr;
        result.FullNameEn = applicant.FullNameEn;
        return result;
        #endregion
    }

    private async Task<ConferenceModification> GetConferenceModificationAsync(
        UpdateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await conferenceModificationRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);
    }

    private async Task<ApplicationInboxRequest> GetInboxAsync(
        UpdateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException("Inbox not found");
    }

    private async Task<LookupData> FetchLookupDataAsync(
        UpdateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.ConcatedModels.SummitPlace.FKLocationId,
            cancellationToken
        );

        var service = await serviceRepository.GetByIdAsync(request.ConcatedModels.FKServiceId, cancellationToken);

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);

        return new LookupData(status, location, service, process);
    }

    private async Task UpdateHallsAsync(
        ConferenceModification conferenceModification,
        UpdateConferenceModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var halls = request.ConcatedModels.SummitPlace?.Halls;
        if (halls == null)
            return;

        var dbHalls = (
            await conferenceModificationHallRepository.FindByConditionAsync(x =>
                x.ConferenceModificationId == conferenceModification.Id
            )
        ).ToList();

        conferenceModificationHallRepository.RemoveRange(dbHalls);
        halls.ToList().ForEach(h => h.Id = 0);
        conferenceModification.Halls = mapper.Map<List<ConferenceModificationHall>>(halls);
        //var newHallIds = halls.Select(h => h.HallId).Where(id => id > 0).ToList();

        //// Load existing halls if not loaded
        //if (ConferenceModification.Halls == null)
        //{
        //    await ConferenceModificationRepository
        //        .GetAll()
        //        .Where(x => x.Id == ConferenceModification.Id)
        //        .Include(x => x.Halls)
        //        .LoadAsync(cancellationToken);
        //}

        //var currentHallIds = ConferenceModification.Halls?.Select(h => h.HallId).ToList() ?? new List<int>();

        //// Remove halls no longer needed
        //var hallsToRemove = ConferenceModification.Halls?.Where(h => !newHallIds.Contains(h.HallId)).ToList();

        //if (hallsToRemove?.Any() == true)
        //{
        //    foreach (var hall in hallsToRemove)
        //    {
        //        ConferenceModification.Halls?.Remove(hall);
        //    }
        //}

        //Conference.Halls.ToList().ForEach(h => h.Id = 0);

        //// Add new halls
        //var hallsToAdd = newHallIds
        //    .Where(id => !currentHallIds.Contains((int)id))
        //    .Select(hallId => new ConferenceModificationHall
        //    {
        //        ConferenceModificationId = ConferenceModification.Id,
        //        HallId = hallId,
        //    });

        //ConferenceModification.Halls ??= new List<ConferenceModificationHall>();

        //foreach (var hall in hallsToAdd)
        //{
        //    ConferenceModification.Halls.Add(hall);
        //}
    }

    private async Task SendToWorkflowAsync(ApplicationInboxRequest inbox, CancellationToken cancellationToken)
    {
        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract
            {
                MessageType = FlowableMessage.CitizenUpdated,
                ProcessInstanceId = inbox.ProcessInstanceId,
            }
        );
    }
}

// ============================================================================
// EXTENSION METHODS - Clean separation of update logic
// ============================================================================
public static class ConferenceModificationExtensions
{
    public static void UpdateFromModel(
        this ConferenceModification entity,
        ConferenceModificationCreateModel model,
        int userId
    )
    {
        entity.IsDateChanged = (bool)model?.SummitModifyToggle?.IsDateChanged;
        entity.IsPlaceChanged = (bool)model?.SummitModifyToggle?.IsPlaceChanged;

        // Date model
        entity.UpdateDateProperties(model.SummitDate);

        // Place model
        entity.UpdatePlaceProperties(model.SummitPlace);

        // Declaration model
        entity.UpdateDeclarationProperties(model.Declaration);

        // Reason model
        entity.UpdateReasonProperties(model.SummitModifyReason);
    }

    private static void UpdateDateProperties(this ConferenceModification entity, SummitDateModel? dateModel)
    {
        if (dateModel == null)
            return;

        entity.IssueDateGregorian = dateModel.IssueDateGregorian ?? DateTime.MinValue;
        entity.DueDateGregorian = dateModel.DueDateGregorian ?? DateTime.MinValue;
        entity.IssueDateHijri = dateModel.IssueDateHijri ?? "";
        entity.IssueDateHijri = dateModel.DueDateHijri ?? "";
        entity.TimeFrom = dateModel.TimeFrom ?? TimeOnly.MinValue;
        entity.TimeTo = dateModel.TimeTo ?? TimeOnly.MinValue;
    }

    private static void UpdatePlaceProperties(
        this ConferenceModification entity,
        SummitModificationPlaceModel? placeModel
    )
    {
        if (placeModel == null)
            return;

        entity.FKLocationCategoryId = placeModel.FKLocationCategoryId;
        entity.FKRegionId = placeModel.FKRegionId;
        entity.FKCityId = placeModel.FKCityId;
        entity.FKLocationId = placeModel.FKLocationId;
        entity.WorkplanDocId = placeModel.WorkplanDocId;
        entity.ProductOwnershipDocId = placeModel.ProductOwnershipDocId;
        entity.GeneralEventPlanDocId = placeModel.GeneralEventPlanDocId;
        entity.BokkEventLocationDocId = placeModel.BokkEventLocationDocId;
        entity.EventLayoutDocId = placeModel.EventLayoutDocId;
        entity.MunicipalLicenseDocId = placeModel.MunicipalLicenseDocId;
        entity.NumberOfDisplayAreas = placeModel.NumberOfDisplayAreas;
        entity.EventVenueSpace = placeModel.EventVenueSpace;
        entity.AmountOfRentedSpace = placeModel.AmountOfRentedSpace;
        entity.LocationLink = placeModel.LocationLink;
        // temporary location fields, otherwise the values from the first submission stay after completing requirements
        entity.IsLocationCategoryPermenant = placeModel.IsLocationCategoryPermenant ?? entity.IsLocationCategoryPermenant;
        entity.Neighborhood = placeModel.Neighborhood;
        entity.Street = placeModel.Street;
        entity.LocationDescription = placeModel.LocationDescription;
        entity.SiteOwnerApprovalDocId = placeModel.SiteOwnerApprovalDocId;
        entity.NumberRegions = (int)placeModel.NumberRegions!;
    }

    private static void UpdateDeclarationProperties(
        this ConferenceModification entity,
        SummitDeclarationModel? declarationModel
    )
    {
        if (declarationModel == null)
            return;

        entity.IsFeesNonRefundable = declarationModel.IsFeesNonRefundable;
        entity.IsCorrectInfo = declarationModel.IsCorrectInfo;
        entity.IsTermsAndConditions = declarationModel.IsTermsAndConditions;
    }

    private static void UpdateReasonProperties(
        this ConferenceModification entity,
        SummitReasonModificationModel? reasonModel
    )
    {
        if (reasonModel == null)
            return;

        entity.EditReason = reasonModel.EditReason;
        entity.Notes = reasonModel.Notes;
    }

    private static void HandelLists() { }
}

public static class ApplicationInboxRequestExtensions
{
    public static void UpdateFromModel(
        this ApplicationInboxRequest entity,
        Conference model,
        LookupData lookupData,
        int userId
    )
    {
        entity.NameAr = model.NameAr;
        entity.NameEn = model.NameEn;
        //entity.RequestNumber = model.RequestNumber;
        entity.LastUpdateDate = DateTime.UtcNow;
        entity.LastUpdateUserId = userId;
        entity.FKServiceId = model.FKServiceId;

        // Lookup data
        entity.HostPlaceAr = lookupData.Location?.NameAr;
        entity.HostPlaceEn = lookupData.Location?.NameEn;
        entity.ProcessNameEn = lookupData.Process?.Name;
        entity.ProcessNameAr = lookupData.Process?.NameAr;
        entity.StatusNameAr = lookupData.Status?.NameAr;
        entity.StatusNameEn = lookupData.Status?.Name;
        entity.ServiceNameAr = lookupData.Service?.NameAr;
        entity.ServiceNameEn = lookupData.Service?.Name;
    }
}

// ============================================================================
// HELPER RECORD FOR LOOKUP DATA
// ============================================================================
public record LookupData(
    Status? Status,
    CapabilitiesHeadquarter? Location,
    core.Entities.Master.Service? Service,
    EnumValue? Process
);
