using System.Data;
using AutoMapper;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.Summit.Forums.Modification;
using core.Entities.Services.Summit.Forums.New;
using Core.Exceptions;
using core.Models.Services;
using core.Models.Services.Summit.Forums.Modification;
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
using static core.Enum.Enum;
using services.Modules.services.ServicesCalenders.Shared;

namespace services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumModificationHandler;

public class UpdateForumModificationHandler(
    IGenericRepository<ForumModification> forumModificationRepository,
    IGenericRepository<ForumModificationHall> forumModificationHallRepository,
    IGenericRepository<Forum> forumRepository,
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
) : IRequestHandler<UpdateForumModificationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateForumModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        ApplicationInboxRequest inbox;
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.ReadCommitted,
            cancellationToken
        );

        try
        {
            var forumModification = await GetForumModificationAsync(request, cancellationToken);

            var forum = (
                await forumRepository.FindByConditionAsync(x => x.Id == forumModification.FKForumId)
            ).FirstOrDefault();

            inbox = await GetInboxAsync(request, cancellationToken);

            var lookupData = await FetchLookupDataAsync(request, cancellationToken);

            inbox.UpdateFromModel(forum, lookupData, userContext.ProfileId.Value);

            forumModification.UpdateFromModel(request.ConcatedModels, userContext.ProfileId.Value);

            await UpdateHallsAsync(forumModification, request, cancellationToken);

            forumModificationRepository.Update(forumModification);
            inbox.Visible = true;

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

            await SendToWorkflowAsync(inbox, cancellationToken);

            #region change flowable variables
            await workflowService.UpdateVariableAsync(
                inbox.ProcessInstanceId,
                FlowableConstants.Variables.IsDateChanged,
                forumModification.IsDateChanged,
                cancellationToken
            );
            await workflowService.UpdateVariableAsync(
                inbox.ProcessInstanceId,
                FlowableConstants.Variables.IsPlaceChanged,
                forumModification.IsPlaceChanged,
                cancellationToken
            );
            #endregion

            #region cron job
            await ApplicationInboxRequestResubmittedJob.StartTrigger(
                schedulerFactory,
                new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber, ExternalMessage = request.ConcatedModels.Note?.ExternalMessage }
            );
            #endregion

            var applicant = await userProfileRepository.GetUserNamesAsync(
                userContext.ProfileId.Value,
                cancellationToken
            );

            var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
            result.FullNameAr = applicant.FullNameAr;
            result.FullNameEn = applicant.FullNameEn;
            return result;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            try
            {
                await transaction.RollbackAsync(cancellationToken);
            }
            catch
            { /* already rolled back */
            }
            throw new BusinessValidationException(
                "The record has been modified by another user. Please refresh and try again."
            );
        }
        catch (Exception ex)
        {
            try
            {
                await transaction.RollbackAsync(cancellationToken);
            }
            catch
            { /* already rolled back */
            }
            throw;
        }
    }

    private async Task<ForumModification> GetForumModificationAsync(
        UpdateForumModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await forumModificationRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException(ErrorMessages.NotFound);
    }

    private async Task<ApplicationInboxRequest> GetInboxAsync(
        UpdateForumModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await applicationInboxRequestRepository.FindByConditionAsync(
                x => x.RequestNumber == request.ConcatedModels.RequestNumber,
                cancellationToken
            ) ?? throw new BusinessValidationException("Inbox not found");
    }

    private async Task<LookupData> FetchLookupDataAsync(
        UpdateForumModificationCommand request,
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
        ForumModification forumModification,
        UpdateForumModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        var halls = request.ConcatedModels.SummitPlace?.Halls;
        if (halls == null)
            return;

        var dbHalls = (
            await forumModificationHallRepository.FindByConditionAsync(x =>
                x.ForumModificationId == forumModification.Id
            )
        ).ToList();

        forumModificationHallRepository.RemoveRange(dbHalls);

        halls.ToList().ForEach(h => h.Id = 0);
        forumModification.Halls = mapper.Map<List<ForumModificationHall>>(halls);
    }

    private async Task SendToWorkflowAsync(ApplicationInboxRequest inbox, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(inbox.ProcessInstanceId))
        {
            return;
        }

        try
        {
            await workflowService.FireMessageAsync(
                new FireFlowableMessageContract
                {
                    MessageType = FlowableMessage.CitizenUpdated,
                    ProcessInstanceId = inbox.ProcessInstanceId,
                }
            );
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}

// ============================================================================
// EXTENSION METHODS
// ============================================================================
public static class ForumModificationExtensions
{
    public static void UpdateFromModel(this ForumModification entity, ForumModificationCreateModel model, int userId)
    {
        entity.IsDateChanged = model?.SummitModifyToggle?.IsDateChanged ?? false;
        entity.IsPlaceChanged = model?.SummitModifyToggle?.IsPlaceChanged ?? false;

        entity.UpdateDateProperties(model.SummitDate);
        entity.UpdatePlaceProperties(model.SummitPlace);
        entity.UpdateDeclarationProperties(model.Declaration);
        entity.UpdateReasonProperties(model.SummitModifyReason);
    }

    private static void UpdateDateProperties(this ForumModification entity, SummitDateModel? dateModel)
    {
        if (dateModel == null)
            return;

        entity.IssueDateGregorian = dateModel.IssueDateGregorian ?? DateTime.MinValue;
        entity.DueDateGregorian = dateModel.DueDateGregorian ?? DateTime.MinValue;
        entity.IssueDateHijri = dateModel.IssueDateHijri ?? "";
        entity.DueDateHijri = dateModel.DueDateHijri ?? "";
        entity.TimeFrom = dateModel.TimeFrom ?? TimeOnly.MinValue;
        entity.TimeTo = dateModel.TimeTo ?? TimeOnly.MinValue;
    }

    private static void UpdatePlaceProperties(this ForumModification entity, SummitModificationPlaceModel? placeModel)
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
        entity.NumberRegions = placeModel.NumberRegions ?? 0;
    }

    private static void UpdateDeclarationProperties(
        this ForumModification entity,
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
        this ForumModification entity,
        SummitReasonModificationModel? reasonModel
    )
    {
        if (reasonModel == null)
            return;

        entity.EditReason = reasonModel.EditReason;
        entity.Notes = reasonModel.Notes;
    }
}

public static class ApplicationInboxRequestExtensions
{
    public static void UpdateFromModel(
        this ApplicationInboxRequest entity,
        Forum model,
        LookupData lookupData,
        int userId
    )
    {
        entity.NameAr = model.NameAr;
        entity.NameEn = model.NameEn;
        entity.LastUpdateDate = DateTime.UtcNow;
        entity.LastUpdateUserId = userId;
        entity.FKServiceId = model.FKServiceId;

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
// LOOKUP DATA RECORD
// ============================================================================
public record LookupData(
    Status? Status,
    CapabilitiesHeadquarter? Location,
    core.Entities.Master.Service? Service,
    EnumValue? Process
);
