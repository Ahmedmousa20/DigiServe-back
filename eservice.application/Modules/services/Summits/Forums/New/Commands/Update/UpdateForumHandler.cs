using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Summit.Forums.New;
using core.Models.Services;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;
using services.Modules.services.ServicesCalenders.Commands.DeleteServicesCalenderByRequestNumber;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;
using forumModel = core.Entities.Services.Summit.Forums.New.Forum;
using core.Entities.services;

namespace services.Modules.services.Summits.Forums.New.Commands.Update;

public class UpdateForumHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<forumModel> forumRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<ForumHall> forumHallRepository,
    IGenericRepository<ForumTargetGroups> forumTargetGroupsRepository,
    IGenericRepository<ForumInternationalPreviousEventLocation> forumInternationalPreviousEventLocationRepository,
    IGenericRepository<ForumLocalPreviousEventLocation> forumLocalPreviousEventLocationRepository,
    IGenericRepository<ForumSideEvent> forumSideEventRepository,
    IGenericRepository<ForumSponsors> forumSponsorsRepository,
    IGenericRepository<ForumTargetEntities> forumTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<ForumMediaCoverageLevel> forumMediaCoverageLevelRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateForumCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateForumCommand request,
        CancellationToken cancellationToken
    )
    {
        var forum = (
            await forumRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.ForumTargetGroups,
                x => x.ForumTargetEntities,
                x => x.ForumInternationalPreviousEventLocation,
                x => x.ForumLocalPreviousEventLocation,
                x => x.ForumMediaCoverageLevels,
                x => x.ForumSponsors,
                x => x.ForumSideEvent,
                x => x.ForumInternalSpeakers,
                x => x.ForumExternalSpeaker,
                x => x.ForumParticipatingCountries
            )
        ).FirstOrDefault();

        await removeAllSubLists(forum);

        mapper.Map(request.Model.SummitAttendance, forum);
        mapper.Map(request.Model.SummitOwnerAndStaff, forum);
        mapper.Map(request.Model.SummitClassificationAndTitle, forum);
        mapper.Map(request.Model.SummitPlace, forum);
        mapper.Map(request.Model.SummitPlace, forum);
        mapper.Map(request.Model.ForumParticipantsData, forum);
        mapper.Map(request.Model.SummitSpeakersParticipants, forum);

        forum.Halls.ToList().ForEach(h => h.Id = 0);
        forum.Halls.ToList().ForEach(h => h.Hall = null);
        forum.ForumTargetEntities.ToList().ForEach(h => h.Id = 0);
        forum.ForumTargetGroups.ToList().ForEach(h => h.Id = 0);
        forum.ForumMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        forum.ForumInternationalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        forum.ForumLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        forum.ForumSideEvent.ToList().ForEach(h => h.Id = 0);
        forum.ForumSponsors.ToList().ForEach(h => h.Id = 0);
        forum.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
            request.Model.SummitAttendance.LocalAttendeesNumber.Value,
            request.Model.SummitAttendance.InternationalAttendeesNumber.Value,
            0.15,
            request
                .Model.SummitSpeakersParticipants?.SummitParticipatingCountries?.Select(x => x.FKCountryId)
                .ToHashSet()
                .Count() ?? 0,
            (request.Model.SummitSpeakersParticipants?.LocalMaleSpeakersCount ?? 0)
                + (request.Model.SummitSpeakersParticipants?.LocalFemaleSpeakersCount ?? 0),
            (request.Model.SummitSpeakersParticipants?.InternationalMaleSpeakersCount ?? 0)
                + (request.Model.SummitSpeakersParticipants?.InternationalFemaleSpeakersCount ?? 0),
            request.Model.ForumParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.ForumParticipantsData?.InternationalParticipantsCount ?? 0
        );
        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            forum.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = forum.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == forum.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = forum.NameEn;
        inbox.NameAr = forum.NameAr;
        inbox.ShortName = forum.NameEn;
        inbox.IsLocalEvent = forum.IsLocalEvent;
        inbox.Visible = true;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await SyncServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        #region cron job
        await ApplicationInboxRequestResubmittedJob.StartTrigger(
            schedulerFactory,
            new()
            {
                ActorUserId = userContext.UserId.Value,
                ApplicantUserId = userContext.UserId.Value,
                RequestNumber = forum.RequestNumber,
                ServiceType = (ServiceType)forum.FKServiceId,
                ExternalMessage = request.Model.TermsAndConditionsAgreement?.ApplicantNotesOnRequest,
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

    private async Task removeAllSubLists(forumModel forum)
    {
        forumHallRepository.RemoveRange(forum.Halls);
        forumTargetGroupsRepository.RemoveRange(forum.ForumTargetGroups);
        forumTargetEntitiesRepository.RemoveRange(forum.ForumTargetEntities);
        forumInternationalPreviousEventLocationRepository.RemoveRange(forum.ForumInternationalPreviousEventLocation);
        forumLocalPreviousEventLocationRepository.RemoveRange(forum.ForumLocalPreviousEventLocation);
        forumSideEventRepository.RemoveRange(forum.ForumSideEvent);
        forumMediaCoverageLevelRepository.RemoveRange(forum.ForumMediaCoverageLevels);

        var files = await serviceAttachmentRepository.FindByConditionAsync(x => x.RequestNumber == forum.RequestNumber);
        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateForumCommand request,
        ApplicationInboxRequest inbox,
        CancellationToken cancellationToken
    )
    {
        var terms = request.Model.TermsAndConditionsAgreement;

        // The applicant may have unticked the box, replaced the documents or
        // left them alone; dropping what is stored first covers every case.
        await mediator.Send(
            new DeleteServicesCalenderByRequestNumberCommand(inbox.RequestNumber),
            cancellationToken
        );

        if (
            terms?.AddedToElectronicPortalCalendar != true
            || terms.CalenderDocs is null
            || terms.CalenderDocs.Count == 0
        )
            return;

        await mediator.Send(
            new CreateServicesCalenderCommand(
                new CreateServicesCalenderModel
                {
                    FkRequestId = inbox.Id,
                    RequestNumber = inbox.RequestNumber,
                    Docs = terms.CalenderDocs,
                    CalenderDeclaration = terms.CalenderDeclaration,
                }
            ),
            cancellationToken
        );
    }
}
