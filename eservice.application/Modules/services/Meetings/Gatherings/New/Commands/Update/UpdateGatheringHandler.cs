using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Extensions;
using core.Models.ReplyMessages;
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
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.Update;

internal sealed class UpdateGatheringHandler(
    IGatheringRepository gatheringRepository,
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
    IUserProfileRepository userProfileRepository,
    IGenericRepository<ReplyMessage> replyMessageRepository
) : IRequestHandler<UpdateGatheringCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateGatheringCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var gathering = await UpdateGatheringEntityAsync(request, cancellationToken);
        ApplicationInboxRequest inbox = await UpdateExistingInboxAsync(
            request,
            gathering,
            linkedAccount,
            cancellationToken
        );
        var externalNote = await PersistExternalNoteAsync(
            request.Model.Note,
            gathering.RequestNumber,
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
                RequestNumber = gathering.RequestNumber,
                ServiceType = (ServiceType)gathering.FKServiceId,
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

    async Task<ReplyMessage?> PersistExternalNoteAsync(
        ReplyMessageModel replyMessageModel,
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var externalNote = mapper.Map<ReplyMessage>(replyMessageModel);

        if (externalNote.HasValue() && externalNote.ExternalMessage.HasValue())
        {
            externalNote.RequestNumber = requestNumber;
            // the applicant only writes an external message; InternalMessage is NOT NULL in the DB
            externalNote.InternalMessage ??= string.Empty;
            // ReplyMessage derives from BaseEntity, not TransactionEntityBase, so SaveChangesAsync
            // never stamps its audit columns - CreationUserId is a required FK and must be set here
            externalNote.CreationUserId = userContext.ProfileId.Value;
            externalNote.CreationDate = DateTime.UtcNow;
            await replyMessageRepository.AddAsync(externalNote, cancellationToken);
        }
        return externalNote;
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

    private async Task<Gathering> UpdateGatheringEntityAsync(
        UpdateGatheringCommand request,
        CancellationToken cancellationToken
    )
    {
        var gathering = await gatheringRepository.GetByRequestNumberForUpdateAsync(
            request.Model.RequestNumber,
            cancellationToken
        );
        gathering.Halls.Clear();
        gathering.GatheringMediaCoverageLevels.Clear();
        gathering.Halls = request.Model.MeetingHostPlaceModel.HallIds.Any()
            ? request
                .Model.MeetingHostPlaceModel.HallIds.Select(hall => new GatheringHall { FKHallId = hall.FkHallId })
                .ToList()
            : new();
        mapper.Map(request.Model.MeetingRequestApprovalModel, gathering);
        mapper.Map(request.Model.MeetingRequestDataModel, gathering);
        mapper.Map(request.Model.MeetingHostPlaceModel, gathering);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, gathering);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, gathering);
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
                        RequestNumber = gathering.RequestNumber,
                    })
                    .ToList()
            );

        gatheringRepository.Update(gathering);
        return gathering;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        UpdateGatheringCommand request,
        Gathering gathering,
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

        inbox.ShortName = gathering.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)RequestProcessType.New;
        inbox.RequestNumber = gathering.RequestNumber;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;
        inbox.ShortName = gathering.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.FKServiceId = gathering.FKServiceId;
        inbox.IssueDateGregorian = gathering.IssueDateGregorian;
        inbox.DueDateGregorian = gathering.DueDateGregorian;
        inbox.HostPlaceAr = location.NameAr;
        inbox.HostPlaceEn = location.NameEn;
        inbox.NameAr = gathering.NameAr;
        inbox.NameEn = gathering.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.Visible = true;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }
}
