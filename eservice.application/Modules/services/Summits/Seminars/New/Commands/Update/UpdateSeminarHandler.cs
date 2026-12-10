using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Summit.Seminars.New;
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
using services.Modules.services.Summits.Seminars.New.Commands.Update;
using static core.Enum.Enum;
using core.Entities.services;

namespace services.Modules.services.Exhbition.Seminars.New.Commands.Update;

public class UpdateSeminarHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Seminar> SeminarRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<SeminarHall> SeminarHallRepository,
    IGenericRepository<SeminarTargetGroups> SeminarTargetGroupsRepository,
    IGenericRepository<SeminarInternationalPreviousEventLocation> SeminarInternationalPreviousEventLocationRepository,
    IGenericRepository<SeminarLocalPreviousEventLocation> SeminarLocalPreviousEventLocationRepository,
    IGenericRepository<SeminarSideEvent> SeminarSideEventRepository,
    IGenericRepository<SeminarSponsors> SeminarSponsorsRepository,
    IGenericRepository<SeminarTargetEntities> SeminarTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<SeminarMediaCoverageLevel> SeminarMediaCoverageLevelRepository,
    IGenericRepository<SeminarExternalSpeaker> SeminarExternalSpeakerRepository,
    IGenericRepository<SeminarInternalSpeaker> SeminarInternalSpeakerRepository,
    IGenericRepository<SeminarParticipatingCountries> SeminarParticipatingCountriesRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateSeminarCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateSeminarCommand request,
        CancellationToken cancellationToken
    )
    {
        var Seminar = (
            await SeminarRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.SeminarTargetGroups,
                x => x.SeminarTargetEntities,
                x => x.SeminarInternationalPreviousEventLocation,
                x => x.SeminarLocalPreviousEventLocation,
                x => x.SeminarMediaCoverageLevels,
                x => x.SeminarSponsors,
                x => x.SeminarSideEvent,
                x => x.SeminarExternalSpeakers,
                x => x.SeminarInternalSpeakers,
                x => x.SeminarParticipatingCountries
            )
        ).FirstOrDefault();

        await removeAllSubLists(Seminar);

        mapper.Map(request.Model.SummitAttendance, Seminar);
        mapper.Map(request.Model.SummitOwnerAndStaff, Seminar);
        mapper.Map(request.Model.SummitClassificationAndTitle, Seminar);
        mapper.Map(request.Model.SummitPlace, Seminar);
        mapper.Map(request.Model.SummitDate, Seminar);
        mapper.Map(request.Model.SeminarParticipantsData, Seminar);
        mapper.Map(request.Model.SummitSpeakersParticipants, Seminar);

        Seminar.Halls.ToList().ForEach(h => h.Id = 0);
        Seminar.Halls.ToList().ForEach(h => h.Hall = null);
        Seminar.SeminarTargetEntities.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarTargetGroups.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarInternationalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarSideEvent.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarSponsors.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarExternalSpeakers.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarInternalSpeakers.ToList().ForEach(h => h.Id = 0);
        Seminar.SeminarParticipatingCountries.ToList().ForEach(h => h.Id = 0);
        Seminar.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
                + (request.Model.SummitSpeakersParticipants?.InternationalFemaleSpeakersCount ?? 0)
        );
        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            Seminar.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = Seminar.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == Seminar.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = Seminar.NameEn;
        inbox.NameAr = Seminar.NameAr;
        inbox.ShortName = Seminar.NameEn;
        inbox.IsLocalEvent = Seminar.IsLocalEvent;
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
                RequestNumber = Seminar.RequestNumber,
                ServiceType = (ServiceType)Seminar.FKServiceId,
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

    private async Task removeAllSubLists(Seminar Seminar)
    {
        SeminarHallRepository.RemoveRange(Seminar.Halls);
        SeminarTargetGroupsRepository.RemoveRange(Seminar.SeminarTargetGroups);
        SeminarTargetEntitiesRepository.RemoveRange(Seminar.SeminarTargetEntities);
        SeminarInternationalPreviousEventLocationRepository.RemoveRange(
            Seminar.SeminarInternationalPreviousEventLocation
        );
        SeminarLocalPreviousEventLocationRepository.RemoveRange(Seminar.SeminarLocalPreviousEventLocation);
        SeminarSideEventRepository.RemoveRange(Seminar.SeminarSideEvent);
        SeminarExternalSpeakerRepository.RemoveRange(Seminar.SeminarExternalSpeakers);
        SeminarInternalSpeakerRepository.RemoveRange(Seminar.SeminarInternalSpeakers);
        SeminarParticipatingCountriesRepository.RemoveRange(Seminar.SeminarParticipatingCountries);
        SeminarMediaCoverageLevelRepository.RemoveRange(Seminar.SeminarMediaCoverageLevels);

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == Seminar.RequestNumber
        );
        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateSeminarCommand request,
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
