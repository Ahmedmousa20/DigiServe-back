using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Workshops;
using core.Models.Services;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Admin.Master.Service;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Lookup.Look_Up;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Workshops.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Workshops.New.Commands.Update;

internal sealed class UpdateWorkshopHandler(
    IWorkshopRepository workshopRepository,
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ILookupRepository lookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IMapper mapper,
    IUserContext userContext,
    ILinkedAccountRepository linkedAccountRepository,
    IWorkflowService workflowService,
    IGenericRepository<EnumValue> enumValueRepository,
    IServiceRepository serviceRepository,
    ISubLookupRepository subLookupRepository,
    IStatusRepository statusRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    ISchedulerFactory schedulerFactory,
    IUserProfileRepository userProfileRepository
) : IRequestHandler<UpdateWorkshopCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateWorkshopCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var workshop = await UpdateWorkshopEntityAsync(request, cancellationToken);
        ApplicationInboxRequest inbox = await UpdateExistingInboxAsync(
            request,
            workshop,
            linkedAccount,
            cancellationToken
        );
        // this line commented to disable workflow start temporarily, must work on it later
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        await SendToWorkflowAsync(inbox, cancellationToken);

        #region cron job
        await ApplicationInboxRequestResubmittedJob.StartTrigger(
            schedulerFactory,
            new()
            {
                ActorUserId = userContext.UserId.Value,
                ApplicantUserId = userContext.UserId.Value,
                RequestNumber = workshop.RequestNumber,
                ServiceType = (ServiceType)workshop.FKServiceId,
                ExternalMessage = request.Model.MeetingRequestApprovalModel?.ApplicantNotesOnRequest,
            }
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

    async Task SendToWorkflowAsync(ApplicationInboxRequest inbox, CancellationToken cancellationToken)
    {
        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                MessageType = FlowableMessage.CitizenUpdated,
                ProcessInstanceId = inbox.ProcessInstanceId,
            }
        );
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<Workshop> UpdateWorkshopEntityAsync(
        UpdateWorkshopCommand request,
        CancellationToken cancellationToken
    )
    {
        var workshop = await workshopRepository.GetByRequestNumberForUpdateAsync(
            request.Model.RequestNumber,
            cancellationToken
        );
        workshop.Halls.Clear();
        workshop.WorkshopMediaCoverageLevels.Clear();
        workshop.Halls = request.Model.MeetingHostPlaceModel.HallIds.Any()
            ? request
                .Model.MeetingHostPlaceModel.HallIds.Select(hall => new WorkshopHall { FKHallId = hall.FkHallId })
                .ToList()
            : new();
        mapper.Map(request.Model.MeetingRequestApprovalModel, workshop);
        mapper.Map(request.Model.MeetingRequestDataModel, workshop);
        mapper.Map(request.Model.MeetingHostPlaceModel, workshop);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, workshop);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, workshop);
        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == request.Model.RequestNumber
        );

        if (files.Any())
            serviceAttachmentRepository.RemoveRange(files);

        if (request.Model.ServiceAttachmentModel.Urls != null && request.Model.ServiceAttachmentModel.Urls.Any())
            await serviceAttachmentRepository.AddRangeAsync(
                request
                    .Model.ServiceAttachmentModel.Urls.Select(x => new ServiceAttachment()
                    {
                        AttachmentUrl = x,
                        RequestNumber = workshop.RequestNumber,
                    })
                    .ToList()
            );

        workshopRepository.Update(workshop);
        return workshop;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        UpdateWorkshopCommand request,
        Workshop workshop,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        var city = await subLookupRepository.FindByConditionAsync(
            x => x.Id == request.Model.MeetingHostPlaceModel.FKCityId,
            cancellationToken
        );

        var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
            x => x.Id == request.Model.MeetingHostPlaceModel.FKLocationId,
            cancellationToken
        );

        var status = await statusRepository.GetByIdAsync(
            (int)ApplicationRequestStatus.PendingRequestSelection,
            cancellationToken
        );

        inbox.ShortName = workshop.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)RequestProcessType.New;
        inbox.RequestNumber = workshop.RequestNumber;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;
        inbox.ShortName = workshop.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.FKServiceId = workshop.FKServiceId;
        inbox.IssueDateGregorian = workshop.IssueDateGregorian;
        inbox.DueDateGregorian = workshop.DueDateGregorian;
        inbox.HostPlaceAr = location.NameAr;
        inbox.HostPlaceEn = location.NameEn;
        inbox.NameAr = workshop.NameAr;
        inbox.NameEn = workshop.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.Visible = true;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }
}
