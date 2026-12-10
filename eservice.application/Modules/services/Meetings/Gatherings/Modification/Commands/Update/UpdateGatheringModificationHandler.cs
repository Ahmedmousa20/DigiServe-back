using System.Data;
using AutoMapper;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Extensions;
using core.Models.ReplyMessages;
using core.Models.Services;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.Modification;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Helpers;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;

namespace services.Modules.services.Meetings.Gatherings.Modification.Commands.Update;

internal class UpdateGatheringModificationHandler(
    IGatheringModificationRepository gatheringModificationRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ISubLookupRepository subLookupRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<GatheringModificationHall> gatheringModificationHallRepository,
    IWorkflowService workflowService,
    IUserProfileRepository userProfileRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IGenericRepository<ReplyMessage> replyMessageRepository
) : IRequestHandler<UpdateGatheringModificationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateGatheringModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var entity = await gatheringModificationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
        {
            await gatheringModificationHallRepository.ExecuteDeleteAsync(x => x.FKGatheringModificationId == entity.Id);

            var city = await subLookupRepository.GetByIdAsync(
                request.Model.MeetingRequestModificationPlaceModel.FKCityId.Value,
                cancellationToken
            );
        

            var location = await capabilitiesHeadquarterRepository.FindByConditionAsync(
                x => x.Id == (request.Model.MeetingRequestModificationPlaceModel.FKLocationId),
                cancellationToken
            );
          
            inbox.CityEn = city.SubLookupEn;
            inbox.CityAr = city.SubLookupAr;
            inbox.HostPlaceAr = location.NameAr;
            inbox.HostPlaceEn = location.NameEn;
            inbox.FkLocationId = location.Id;

            if (
                request.Model.MeetingRequestModificationPlaceModel.HallIds != null
                && request.Model.MeetingRequestModificationPlaceModel.HallIds.Any()
            )
                await gatheringModificationHallRepository.AddRangeAsync(
                    request
                        .Model.MeetingRequestModificationPlaceModel.HallIds.Select(x => new GatheringModificationHall()
                        {
                            FKHallId = x.FkHallId,
                            FKGatheringModificationId = entity.Id,
                        })
                        .ToList()
                );
        }

        if (request.Model.MeetingModifyToggle.IsDateChanged)
        {
            mapper.Map(request.Model.MeetingRequestModificationDateModel, inbox);
            mapper.Map(request.Model.MeetingRequestModificationDateModel, entity);
        }
        mapper.Map(request.Model.MeetingRequestApprovalModel, inbox);
        mapper.Map(request.Model.MeetingRequestApprovalModel, entity);
        entity.IsPlaceChanged = request.Model.MeetingModifyToggle.IsPlaceChanged;
        entity.IsDateChanged = request.Model.MeetingModifyToggle.IsDateChanged;
        inbox.Visible = true;

        applicationInboxRequestRepository.Update(inbox);
        gatheringModificationRepository.Update(entity);
        var externalNote = await PersistExternalNoteAsync(request.Model.Note, entity.RequestNumber, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        await SendToWorkflowAsync(inbox, cancellationToken);

        #region change flowable variables
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsDateChanged,
            entity.IsDateChanged,
            cancellationToken
        );
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsPlaceChanged,
            entity.IsPlaceChanged,
            cancellationToken
        );
        #endregion

        #region cron job
        await ApplicationInboxRequestResubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData
            {
                RequestNumber = inbox.RequestNumber,
                ExternalMessage = externalNote?.ExternalMessage,
            }
        );
        #endregion

        #region response
        var result = mapper.Map<ApplicationRequestResponseModel>(inbox);
        var applicant = await userProfileRepository.GetUserNamesAsync(userContext.ProfileId.Value, cancellationToken);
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
}
