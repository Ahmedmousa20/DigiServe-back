using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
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
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.Update;
using static core.Enum.Enum;
using core.Entities.services;

namespace services.Modules.services.Exhbition.AccompanyingConsumptives.New.Commands.Update;

public class UpdateAccompanyingConsumptiveHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<AccompanyingConsumptive> AccompanyingConsumptiveRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<AccompanyingConsumptiveHall> AccompanyingConsumptiveHallRepository,
    IGenericRepository<AccompanyingConsumptiveTargetGroup> AccompanyingConsumptiveTargetGroupsRepository,
    IGenericRepository<AccompanyingConsumptiveLocalPreviousEventLocation> SummitLocalPreviousEventLocationRepository,
    IGenericRepository<AccompanyingConsumptiveSideEvent> AccompanyingConsumptiveSideEventRepository,
    IGenericRepository<AccompanyingConsumptiveSponsors> AccompanyingConsumptiveSponsorsRepository,
    IGenericRepository<AccompanyingConsumptiveTargetEntities> AccompanyingConsumptiveTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<AccompanyingConsumptiveMediaCoverageLevel> AccompanyingConsumptiveMediaCoverageLevelRepository,
    IGenericRepository<AccompanyingConsumptiveExternalSpeaker> AccompanyingConsumptiveExternalSpeakerRepository,
    IGenericRepository<AccompanyingConsumptiveInternalSpeaker> AccompanyingConsumptiveInternalSpeakerRepository,
    IGenericRepository<AccompanyingConsumptiveParticipatingCountries> AccompanyingConsumptiveParticipatingCountriesRepository,
    IGenericRepository<AccompanyingConsumptiveProduct> AccompanyingConsumptiveProductRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateAccompanyingConsumptiveCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateAccompanyingConsumptiveCommand request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingConsumptive = (
            await AccompanyingConsumptiveRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.AccompanyingConsumptiveTargetGroups,
                x => x.AccompanyingConsumptiveTargetEntities,
                x => x.AccompanyingConsumptiveLocalPreviousEventLocation,
                x => x.AccompanyingConsumptiveMediaCoverageLevels,
                x => x.AccompanyingConsumptiveSponsors,
                x => x.AccompanyingConsumptiveSideEvent,
                x => x.AccompanyingConsumptiveExternalSpeakers,
                x => x.AccompanyingConsumptiveInternalSpeakers,
                x => x.AccompanyingConsumptiveParticipatingCountries,
                x => x.AccompanyingConsumptiveProducts
            )
        ).FirstOrDefault();

        await removeAllSubLists(AccompanyingConsumptive);

        mapper.Map(request.Model.SummitAttendance, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitOwnerAndStaff, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitClassificationAndTitle, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitPlace, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitDate, AccompanyingConsumptive);
        mapper.Map(request.Model.AccompanyingConsumptiveParticipantsData, AccompanyingConsumptive);
        mapper.Map(request.Model.SummitSpeakersParticipants, AccompanyingConsumptive);

        AccompanyingConsumptive.Halls.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.Halls.ToList().ForEach(h => h.Hall = null);
        AccompanyingConsumptive.AccompanyingConsumptiveTargetEntities.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveTargetGroups.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveSideEvent.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveSponsors.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveExternalSpeakers.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveInternalSpeakers.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveParticipatingCountries.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.AccompanyingConsumptiveProducts.ToList().ForEach(h => h.Id = 0);
        AccompanyingConsumptive.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
            request.Model.AccompanyingConsumptiveParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.AccompanyingConsumptiveParticipantsData?.InternationalParticipantsCount ?? 0
        );
        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            AccompanyingConsumptive.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = AccompanyingConsumptive.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == AccompanyingConsumptive.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = AccompanyingConsumptive.NameEn;
        inbox.NameAr = AccompanyingConsumptive.NameAr;
        inbox.ShortName = AccompanyingConsumptive.NameEn;
        inbox.IsLocalEvent = AccompanyingConsumptive.IsLocalEvent;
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
                RequestNumber = AccompanyingConsumptive.RequestNumber,
                ServiceType = (ServiceType)AccompanyingConsumptive.FKServiceId,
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

    private async Task removeAllSubLists(AccompanyingConsumptive AccompanyingConsumptive)
    {
        AccompanyingConsumptiveHallRepository.RemoveRange(AccompanyingConsumptive.Halls);
        AccompanyingConsumptiveTargetGroupsRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveTargetGroups
        );
        AccompanyingConsumptiveTargetEntitiesRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveTargetEntities
        );
        SummitLocalPreviousEventLocationRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveLocalPreviousEventLocation
        );
        AccompanyingConsumptiveSideEventRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveSideEvent
        );
        AccompanyingConsumptiveExternalSpeakerRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveExternalSpeakers
        );
        AccompanyingConsumptiveInternalSpeakerRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveInternalSpeakers
        );
        AccompanyingConsumptiveParticipatingCountriesRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveParticipatingCountries
        );
        AccompanyingConsumptiveMediaCoverageLevelRepository.RemoveRange(
            AccompanyingConsumptive.AccompanyingConsumptiveMediaCoverageLevels
        );

        AccompanyingConsumptiveProductRepository.RemoveRange(AccompanyingConsumptive.AccompanyingConsumptiveProducts);

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == AccompanyingConsumptive.RequestNumber
        );

        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateAccompanyingConsumptiveCommand request,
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
