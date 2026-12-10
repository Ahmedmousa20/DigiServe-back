using System.Data;
using AutoMapper;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.services;
using core.Entities.Services.Exhibition.Commercials.Modification;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Models.services.Exhibition;
using core.Models.Services;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using core.Models.Services.Exhibition.Modification;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using Core.Exceptions;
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
using Microsoft.EntityFrameworkCore;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using Services.Error;
using static core.Enum.Enum;
using CommercialModificationEntity = core.Entities.Services.Exhibition.Commercials.Modification.CommercialModification;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialModification;

public class UpdateCommercialModificationHandler(
    IGenericRepository<CommercialModificationEntity> commercialModificationRepository,
    IGenericRepository<CommercialModificationHall> commercialModificationHallRepository,
    IGenericRepository<Commercial> commercialRepository,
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
) : IRequestHandler<UpdateCommercialModificationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateCommercialModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );

        try
        {
            // Fetch entities
            var CommercialModification = await GetCommercialModificationAsync(request, cancellationToken);
            var commercial = (
                await commercialRepository.FindByConditionAsync(x => x.Id == CommercialModification.FKCommercialId)
            ).FirstOrDefault();
            var inbox = await GetInboxAsync(request, cancellationToken);

            // Fetch lookup data
            var lookupData = await FetchLookupDataAsync(request, cancellationToken);

            // Update entities using extension methods
            inbox.UpdateFromModel(commercial, lookupData, userContext.ProfileId.Value);

            CommercialModification.UpdateFromModel(request.ConcatedModels, userContext.ProfileId.Value);

            // Update halls collection
            await UpdateHallsAsync(CommercialModification, request, cancellationToken);

            inbox.Visible = true;

            commercialModificationRepository.Update(CommercialModification);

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
                CommercialModification.IsDateChanged,
                cancellationToken
            );
            await workflowService.UpdateVariableAsync(
                inbox.ProcessInstanceId,
                FlowableConstants.Variables.IsPlaceChanged,
                CommercialModification.IsPlaceChanged,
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
            var applicant = await userProfileRepository.GetUserNamesAsync(
                userContext.ProfileId.Value,
                cancellationToken
            );
            var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
            result.FullNameAr = applicant.FullNameAr;
            result.FullNameEn = applicant.FullNameEn;
            return result;
            #endregion
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new BusinessValidationException(
                "The record has been modified by another user. Please refresh and try again."
            );
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<CommercialModificationEntity> GetCommercialModificationAsync(
        UpdateCommercialModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await commercialModificationRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);
    }

    private async Task<ApplicationInboxRequest> GetInboxAsync(
        UpdateCommercialModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException("Inbox not found");
    }

    private async Task<LookupData> FetchLookupDataAsync(
        UpdateCommercialModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.UnderProcessing,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.ConcatedModels.CommercialPlace.FKLocationId,
            cancellationToken
        );

        var service = await serviceRepository.GetByIdAsync(request.ConcatedModels.FKServiceId, cancellationToken);

        var process = await enumRepository.GetByIdAsync((int)ApplicationProcessType.Modification);

        return new LookupData(status, location, service, process);
    }

    private async Task UpdateHallsAsync(
        CommercialModificationEntity CommercialModification,
        UpdateCommercialModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var halls = request.ConcatedModels.CommercialPlace?.Halls;
        if (halls == null)
            return;

        var dbHalls = (
            await commercialModificationHallRepository.FindByConditionAsync(x =>
                x.CommercialModificationId == CommercialModification.Id
            )
        ).ToList();

        commercialModificationHallRepository.RemoveRange(dbHalls);
        halls.ToList().ForEach(h => h.Id = 0);
        CommercialModification.Halls = mapper.Map<List<CommercialModificationHall>>(halls);
        //var newHallIds = halls.Select(h => h.HallId).Where(id => id > 0).ToList();

        //// Load existing halls if not loaded
        //if (CommercialModification.Halls == null)
        //{
        //    await commercialModificationRepository
        //        .GetAll()
        //        .Where(x => x.Id == CommercialModification.Id)
        //        .Include(x => x.Halls)
        //        .LoadAsync(cancellationToken);
        //}

        //var currentHallIds = CommercialModification.Halls?.Select(h => h.HallId).ToList() ?? new List<int>();

        //// Remove halls no longer needed
        //var hallsToRemove = CommercialModification.Halls?.Where(h => !newHallIds.Contains(h.HallId)).ToList();

        //if (hallsToRemove?.Any() == true)
        //{
        //    foreach (var hall in hallsToRemove)
        //    {
        //        CommercialModification.Halls?.Remove(hall);
        //    }
        //}

        //commercial.Halls.ToList().ForEach(h => h.Id = 0);

        //// Add new halls
        //var hallsToAdd = newHallIds
        //    .Where(id => !currentHallIds.Contains((int)id))
        //    .Select(hallId => new CommercialModificationHall
        //    {
        //        CommercialModificationId = CommercialModification.Id,
        //        HallId = hallId,
        //    });

        //CommercialModification.Halls ??= new List<CommercialModificationHall>();

        //foreach (var hall in hallsToAdd)
        //{
        //    CommercialModification.Halls.Add(hall);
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
public static class CommercialModificationExtensions
{
    public static void UpdateFromModel(
        this CommercialModificationEntity entity,
        CommercialModificationCreateModel model,
        int userId
    )
    {
        entity.IsDateChanged = (bool)model?.CommercialModifyToggle?.IsDateChanged;
        entity.IsPlaceChanged = (bool)model?.CommercialModifyToggle?.IsPlaceChanged;

        // Date model
        entity.UpdateDateProperties(model.CommercialDate);

        // Place model
        entity.UpdatePlaceProperties(model.CommercialPlace);

        // Declaration model
        entity.UpdateDeclarationProperties(model.Declaration);

        // Reason model
        entity.UpdateReasonProperties(model.CommercialModifyReason);
    }

    private static void UpdateDateProperties(this CommercialModificationEntity entity, CommercialDateModel? dateModel)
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
        this CommercialModificationEntity entity,
        CommercialModificationPlaceModel? placeModel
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
        entity.SiteOwnerApprovalDocId = placeModel.SiteOwnerApprovalDocId;
        entity.NumberOfDisplayAreas = placeModel.NumberOfDisplayAreas;
        entity.EventVenueSpace = placeModel.EventVenueSpace;
        entity.AmountOfRentedSpace = placeModel.AmountOfRentedSpace;
        entity.Neighborhood = placeModel.Neighborhood;
        entity.Street = placeModel.Street;
        entity.LocationDescription = placeModel.LocationDescription;
        entity.LocationLink = placeModel.LocationLink;
        entity.NumberRegions = (int)placeModel.NumberRegions!;
    }

    private static void UpdateDeclarationProperties(
        this CommercialModificationEntity entity,
        ExhibitionDeclarationModel? declarationModel
    )
    {
        if (declarationModel == null)
            return;

        entity.IsFeesNonRefundable = declarationModel.IsFeesNonRefundable;
        entity.IsCorrectInfo = declarationModel.IsCorrectInfo;
        entity.IsTermsAndConditions = declarationModel.IsTermsAndConditions;
    }

    private static void UpdateReasonProperties(
        this CommercialModificationEntity entity,
        ExhibitionReasonModificationModel? reasonModel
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
        Commercial model,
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
