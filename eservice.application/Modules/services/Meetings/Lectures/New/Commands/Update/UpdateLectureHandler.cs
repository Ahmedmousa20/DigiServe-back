using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.ReplyMessage;
using core.Entities.services;
using core.Entities.Services;
using core.Entities.Services.Meetings.Lecture.New;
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
using infra.Repository.Modules.Services.Meetings.Lectures.New;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;
using LectureTable = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace services.Modules.services.Meetings.Lectures.New.Commands.Update;

internal sealed class UpdateLectureHandler(
    ILectureRepository lectureRepository,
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
    IGenericRepository<ReplyMessage> replyMessageRepository,
    IGenericRepository<ExternalSpeaker> externalSpeakerRepository
) : IRequestHandler<UpdateLectureCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateLectureCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var Lecture = await UpdateLectureEntityAsync(request, cancellationToken);
        ApplicationInboxRequest inbox = await UpdateExistingInboxAsync(
            request,
            Lecture,
            linkedAccount,
            cancellationToken
        );
        var externalNote = await PersistExternalNoteAsync(request.Model.Note, Lecture.RequestNumber, cancellationToken);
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
                RequestNumber = Lecture.RequestNumber,
                ServiceType = (ServiceType)Lecture.FKServiceId,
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

    private async Task<LectureTable> UpdateLectureEntityAsync(
        UpdateLectureCommand request,
        CancellationToken cancellationToken
    )
    {
        var lecture = await lectureRepository.GetByRequestNumberForUpdateAsync(
            request.Model.RequestNumber,
            cancellationToken
        );
        lecture.Halls.Clear();
        lecture.LectureMediaCoverageLevels.Clear();
        lecture.Halls = request.Model.MeetingHostPlaceModel.HallIds.Any()
            ? request
                .Model.MeetingHostPlaceModel.HallIds.Select(hall => new LectureHall { FKHallId = hall.FkHallId })
                .ToList()
            : new();
        mapper.Map(request.Model.MeetingRequestApprovalModel, lecture);
        mapper.Map(request.Model.MeetingRequestDataModel, lecture);
        mapper.Map(request.Model.MeetingHostPlaceModel, lecture);
        mapper.Map(request.Model.MeetingRequestCategoryAndAddressModel, lecture);
        mapper.Map(request.Model.MeetingRequestOwnerDataModel, lecture);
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
                        RequestNumber = lecture.RequestNumber,
                    })
                    .ToList()
            );

        if (
            request.Model.MeetingHostExternalSpeakerModel.HasValue()
            && request.Model.MeetingHostExternalSpeakerModel.IsExternalSpeaker
        )
        {
            var externalSpeaker = await externalSpeakerRepository.FindByConditionAsync(
                x => x.RequestNumber == request.Model.RequestNumber,
                cancellationToken
            );
            if (externalSpeaker != null)
            {
                mapper.Map(request.Model.MeetingHostExternalSpeakerModel, externalSpeaker);
                externalSpeaker.RequestNumber = request.Model.RequestNumber;
                externalSpeakerRepository.Update(externalSpeaker);
            }
            else
            {
                externalSpeaker = mapper.Map<ExternalSpeaker>(request.Model.MeetingHostExternalSpeakerModel);
                externalSpeaker.RequestNumber = lecture.RequestNumber;
                externalSpeaker.CountryCodeNumber = request.Model.MeetingHostExternalSpeakerModel.countryCodeNumber;
                await externalSpeakerRepository.AddAsync(externalSpeaker, cancellationToken);
            }
            lecture.SpeakerId = null;
        }
        else
        {
            await externalSpeakerRepository.ExecuteDeleteAsync(x => x.RequestNumber == request.Model.RequestNumber);
            lecture.SpeakerId = request.Model.MeetingHostExternalSpeakerModel.InternalSpeakerId;
        }

        lectureRepository.Update(lecture);

        return lecture;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        UpdateLectureCommand request,
        LectureTable Lecture,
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

        inbox.ShortName = Lecture.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)RequestProcessType.New;
        inbox.RequestNumber = Lecture.RequestNumber;
        inbox.CityAr = city.SubLookupAr;
        inbox.CityEn = city.SubLookupEn;
        inbox.ShortName = Lecture.ShortName;
        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.FKServiceId = Lecture.FKServiceId;
        //inbox.IssueDateGregorian = Lecture.IssueDateGregorian;
        //inbox.DueDateGregorian = Lecture.DueDateGregorian;
        inbox.HostPlaceAr = location.NameAr;
        inbox.HostPlaceEn = location.NameEn;
        inbox.NameAr = Lecture.NameAr;
        inbox.NameEn = Lecture.NameEn;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkCityId = Lecture.FKCityId;
        inbox.FkRegionId = Lecture.FKRegionId;
        inbox.FkLocationId = Lecture.FKLocationId;
        inbox.Visible = true;
        inbox.IssueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateHijri;
        inbox.DueDateHijri = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateHijri;
        inbox.IssueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian;
        inbox.DueDateGregorian = request.Model.MeetingRequestCategoryAndAddressModel.IssueDateGregorian;

        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }
}
