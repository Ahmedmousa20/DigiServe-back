using System.Data;
using AutoMapper;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using Core.Exceptions;
using core.Models.Services;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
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
using Microsoft.EntityFrameworkCore;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using Services.Error;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveModification;
using static core.Enum.Enum;
using AccompanyingConsumptiveModificationEntity = core.Entities.Services.Summit.AccompanyingConsumptives.Modification.AccompanyingConsumptiveModification;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Exhbition.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveModification;

public class UpdateAccompanyingConsumptiveModificationHandler(
    IGenericRepository<AccompanyingConsumptiveModificationEntity> AccompanyingConsumptiveModificationRepository,
    IGenericRepository<AccompanyingConsumptiveModificationHall> AccompanyingConsumptiveModificationHallRepository,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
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
) : IRequestHandler<UpdateAccompanyingConsumptiveModificationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateAccompanyingConsumptiveModificationCommand request,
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
            var AccompanyingConsumptiveModification = await GetAccompanyingConsumptiveModificationAsync(
                request,
                cancellationToken
            );
            var AccompanyingConsumptive = (
                await AccompanyingConsumptiveRepository.FindByConditionAsync(x =>
                    x.Id == AccompanyingConsumptiveModification.FKAccompanyingConsumptiveId
                )
            ).FirstOrDefault();
            var inbox = await GetInboxAsync(request, cancellationToken);

            // Fetch lookup data
            var lookupData = await FetchLookupDataAsync(request, cancellationToken);

            // Update entities using extension methods
            inbox.UpdateFromModel(AccompanyingConsumptive, lookupData, userContext.ProfileId.Value);

            AccompanyingConsumptiveModification.UpdateFromModel(request.ConcatedModels, userContext.ProfileId.Value);

            // Update halls collection
            await UpdateHallsAsync(AccompanyingConsumptiveModification, request, cancellationToken);

            AccompanyingConsumptiveModificationRepository.Update(AccompanyingConsumptiveModification);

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
                AccompanyingConsumptiveModification.IsDateChanged,
                cancellationToken
            );
            await workflowService.UpdateVariableAsync(
                inbox.ProcessInstanceId,
                FlowableConstants.Variables.IsPlaceChanged,
                AccompanyingConsumptiveModification.IsPlaceChanged,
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

    private async Task<AccompanyingConsumptiveModificationEntity> GetAccompanyingConsumptiveModificationAsync(
        UpdateAccompanyingConsumptiveModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await AccompanyingConsumptiveModificationRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);
    }

    private async Task<ApplicationInboxRequest> GetInboxAsync(
        UpdateAccompanyingConsumptiveModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException("Inbox not found");
    }

    private async Task<LookupData> FetchLookupDataAsync(
        UpdateAccompanyingConsumptiveModificationCommand request,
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
        AccompanyingConsumptiveModificationEntity AccompanyingConsumptiveModification,
        UpdateAccompanyingConsumptiveModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var halls = request.ConcatedModels.SummitPlace?.Halls;
        if (halls == null)
            return;

        var dbHalls = (
            await AccompanyingConsumptiveModificationHallRepository.FindByConditionAsync(x =>
                x.AccompanyingConsumptiveModificationId == AccompanyingConsumptiveModification.Id
            )
        ).ToList();

        AccompanyingConsumptiveModificationHallRepository.RemoveRange(dbHalls);
        halls.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptiveModification.Halls = mapper.Map<List<AccompanyingConsumptiveModificationHall>>(halls);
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
public static class AccompanyingConsumptiveModificationExtensions
{
    public static void UpdateFromModel(
        this AccompanyingConsumptiveModificationEntity entity,
        AccompanyingConsumptiveModificationCreateModel model,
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

    private static void UpdateDateProperties(
        this AccompanyingConsumptiveModificationEntity entity,
        SummitDateModel? dateModel
    )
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
        this AccompanyingConsumptiveModificationEntity entity,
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
        this AccompanyingConsumptiveModificationEntity entity,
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
        this AccompanyingConsumptiveModificationEntity entity,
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
        AccompanyingConsumptive model,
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
