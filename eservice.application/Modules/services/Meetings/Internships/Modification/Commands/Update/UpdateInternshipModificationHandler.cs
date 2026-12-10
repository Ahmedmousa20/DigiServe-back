using System.Data;
using AutoMapper;
using core.Entities.Lookup;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Extensions;
using core.Models.ReplyMessages;
using core.Models.Services;
using core.Models.Services.Meetings.Modification.WriteModels;
using infra.Repository.Modules.Accounts.CapabilitiesHeadquarters;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup.SubLookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Internships.Modification;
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

namespace services.Modules.services.Meetings.Internships.Modification.Commands.Update;

internal class UpdateInternshipModificationHandler(
    IInternshipModificationRepository internshipModificationRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    ISubLookupRepository subLookupRepository,
    ICapabilitiesHeadquarterRepository capabilitiesHeadquarterRepository,
    IGenericRepository<InternshipModificationHall> internshipModificationHallRepository,
    IUserProfileRepository userProfileRepository,
    IUserContext userContext,
    ISchedulerFactory schedulerFactory,
    IGenericRepository<ReplyMessage> replyMessageRepository,
    IWorkflowService workflowService
) : IRequestHandler<UpdateInternshipModificationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateInternshipModificationCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var entity = await internshipModificationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.RequestNumber,
            cancellationToken
        );

        if (request.Model.MeetingModifyToggle.IsPlaceChanged)
        {
            await internshipModificationHallRepository.ExecuteDeleteAsync(x =>
                x.FKInternshipModificationId == entity.Id
            );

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
                await internshipModificationHallRepository.AddRangeAsync(
                    request
                        .Model.MeetingRequestModificationPlaceModel.HallIds.Select(x => new InternshipModificationHall()
                        {
                            FKHallId = x.FkHallId,
                            FKInternshipModificationId = entity.Id,
                        })
                        .ToList()
                );
            mapper.Map(request.Model.MeetingRequestModificationPlaceModel, entity);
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
        internshipModificationRepository.Update(entity);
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

    private async Task<SubLookup> GetCityAsync(
        MeetingRequestModificationPlaceModel model,
        CancellationToken cancellationToken
    )
    {
        return await subLookupRepository.FindByConditionAsync(x => x.Id == model.FKCityId, cancellationToken);
    }
}
