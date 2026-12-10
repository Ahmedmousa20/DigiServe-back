using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Summit.Conferences.New;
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
using core.Entities.services;

namespace services.Modules.services.Summits.Conferences.New.Commands.Update;

public class UpdateConferenceHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Conference> conferenceRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<ConferenceHall> conferenceHallRepository,
    IGenericRepository<ConferenceTargetGroups> conferenceTargetGroupsRepository,
    IGenericRepository<ConferenceInternationalPreviousEventLocation> conferenceInternationalPreviousEventLocationRepository,
    IGenericRepository<ConferenceLocalPreviousEventLocation> conferenceLocalPreviousEventLocationRepository,
    IGenericRepository<ConferenceSideEvent> conferenceSideEventRepository,
    IGenericRepository<ConferenceSponsors> conferenceSponsorsRepository,
    IGenericRepository<ConferenceTargetEntities> conferenceTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<ConferenceMediaCoverageLevel> conferenceMediaCoverageLevelRepository,
    IGenericRepository<ConferenceInternalSpeaker> ConferenceInternalSpeakerRepository,
    IGenericRepository<ConferenceExternalSpeaker> ConferenceExternalSpeakerRepository,
    IGenericRepository<ConferenceParticipatingCountries> ConferenceParticipatingCountriesRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateConferenceCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateConferenceCommand request,
        CancellationToken cancellationToken
    )
    {
        var conference = (
            await conferenceRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.ConferenceTargetGroups,
                x => x.ConferenceTargetEntities,
                x => x.ConferenceInternationalPreviousEventLocation,
                x => x.ConferenceLocalPreviousEventLocation,
                x => x.ConferenceMediaCoverageLevels,
                x => x.ConferenceSponsors,
                x => x.ConferenceSideEvent,
                x => x.ConferenceInternalSpeakers,
                x => x.ConferenceExternalSpeaker,
                x => x.ConferenceParticipatingCountries
            )
        ).FirstOrDefault();

        await removeAllSubLists(conference);

        mapper.Map(request.Model.SummitAttendance, conference);
        mapper.Map(request.Model.SummitOwnerAndStaff, conference);
        mapper.Map(request.Model.SummitClassificationAndTitle, conference);
        mapper.Map(request.Model.SummitPlace, conference);
        mapper.Map(request.Model.SummitDate, conference);
        mapper.Map(request.Model.ConferenceParticipantsData, conference);
        mapper.Map(request.Model.SummitSpeakersParticipants, conference);

        conference.Halls.ToList().ForEach(h => h.Id = 0);
        conference.Halls.ToList().ForEach(h => h.Hall = null);
        conference.ConferenceTargetEntities.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceTargetGroups.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceInternationalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceSideEvent.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceSponsors.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceInternalSpeakers.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceExternalSpeaker.ToList().ForEach(h => h.Id = 0);
        conference.ConferenceExternalSpeaker.ToList().ForEach(h => h.ParentRequestNumber = conference.RequestNumber);
        conference.ConferenceParticipatingCountries.ToList().ForEach(h => h.Id = 0);
        conference.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
            request.Model.ConferenceParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.ConferenceParticipantsData?.InternationalParticipantsCount ?? 0
        );
        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            conference.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = conference.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == conference.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = conference.NameEn;
        inbox.NameAr = conference.NameAr;
        inbox.ShortName = conference.NameEn;
        inbox.IsLocalEvent = conference.IsLocalEvent;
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
                RequestNumber = conference.RequestNumber,
                ServiceType = (ServiceType)conference.FKServiceId,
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

    private async Task removeAllSubLists(Conference conference)
    {
        conferenceHallRepository.RemoveRange(conference.Halls);
        conferenceTargetGroupsRepository.RemoveRange(conference.ConferenceTargetGroups);
        conferenceTargetEntitiesRepository.RemoveRange(conference.ConferenceTargetEntities);
        conferenceInternationalPreviousEventLocationRepository.RemoveRange(
            conference.ConferenceInternationalPreviousEventLocation
        );
        conferenceLocalPreviousEventLocationRepository.RemoveRange(conference.ConferenceLocalPreviousEventLocation);
        conferenceSideEventRepository.RemoveRange(conference.ConferenceSideEvent);
        conferenceMediaCoverageLevelRepository.RemoveRange(conference.ConferenceMediaCoverageLevels);
        ConferenceInternalSpeakerRepository.RemoveRange(conference.ConferenceInternalSpeakers);
        ConferenceExternalSpeakerRepository.RemoveRange(conference.ConferenceExternalSpeaker);
        ConferenceParticipatingCountriesRepository.RemoveRange(conference.ConferenceParticipatingCountries);
        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == conference.RequestNumber
        );
        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateConferenceCommand request,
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
