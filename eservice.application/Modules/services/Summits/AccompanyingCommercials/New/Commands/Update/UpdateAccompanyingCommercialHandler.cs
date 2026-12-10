using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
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
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Update;
using static core.Enum.Enum;
using core.Entities.services;

namespace services.Modules.services.Exhbition.AccompanyingCommercials.New.Commands.Update;

public class UpdateAccompanyingCommercialHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<AccompanyingCommercial> AccompanyingCommercialRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<AccompanyingCommercialHall> AccompanyingCommercialHallRepository,
    IGenericRepository<AccompanyingCommercialTargetGroup> AccompanyingCommercialTargetGroupsRepository,
    IGenericRepository<AccompanyingCommercialInternationalPreviousEventLocation> AccompanyingCommercialInternationalPreviousEventLocationRepository,
    IGenericRepository<AccompanyingCommercialLocalPreviousEventLocation> AccompanyingCommercialLocalPreviousEventLocationRepository,
    IGenericRepository<AccompanyingCommercialSideEvent> AccompanyingCommercialSideEventRepository,
    IGenericRepository<AccompanyingCommercialSponsors> AccompanyingCommercialSponsorsRepository,
    IGenericRepository<AccompanyingCommercialTargetEntities> AccompanyingCommercialTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<AccompanyingCommercialMediaCoverageLevel> AccompanyingCommercialMediaCoverageLevelRepository,
    IGenericRepository<AccompanyingCommercialExternalSpeaker> AccompanyingCommercialExternalSpeakerRepository,
    IGenericRepository<AccompanyingCommercialInternalSpeaker> AccompanyingCommercialInternalSpeakerRepository,
    IGenericRepository<AccompanyingCommercialParticipatingCountries> AccompanyingCommercialParticipatingCountriesRepository,
    IGenericRepository<AccompanyingCommercialProduct> AccompanyingCommercialProductRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateAccompanyingCommercialCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateAccompanyingCommercialCommand request,
        CancellationToken cancellationToken
    )
    {
        var AccompanyingCommercial = (
            await AccompanyingCommercialRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.AccompanyingCommercialTargetGroups,
                x => x.AccompanyingCommercialTargetEntities,
                x => x.AccompanyingCommercialInternationalPreviousEventLocation,
                x => x.AccompanyingCommercialLocalPreviousEventLocation,
                x => x.AccompanyingCommercialMediaCoverageLevels,
                x => x.AccompanyingCommercialSponsors,
                x => x.AccompanyingCommercialSideEvent,
                x => x.AccompanyingCommercialExternalSpeakers,
                x => x.AccompanyingCommercialInternalSpeakers,
                x => x.AccompanyingCommercialParticipatingCountries,
                x => x.AccompanyingCommercialProducts
            )
        ).FirstOrDefault();

        await removeAllSubLists(AccompanyingCommercial);

        mapper.Map(request.Model.SummitAttendance, AccompanyingCommercial);
        mapper.Map(request.Model.SummitOwnerAndStaff, AccompanyingCommercial);
        mapper.Map(request.Model.SummitClassificationAndTitle, AccompanyingCommercial);
        mapper.Map(request.Model.SummitPlace, AccompanyingCommercial);
        mapper.Map(request.Model.SummitDate, AccompanyingCommercial);
        mapper.Map(request.Model.AccompanyingCommercialParticipantsData, AccompanyingCommercial);
        mapper.Map(request.Model.SummitSpeakersParticipants, AccompanyingCommercial);

        AccompanyingCommercial.Halls.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.Halls.ToList().ForEach(h => h.Hall = null);
        AccompanyingCommercial.AccompanyingCommercialTargetEntities.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialTargetGroups.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialInternationalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialSideEvent.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialSponsors.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialExternalSpeakers.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialInternalSpeakers.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialParticipatingCountries.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.AccompanyingCommercialProducts.ToList().ForEach(h => h.Id = 0);
        AccompanyingCommercial.IsLocalEvent = applicationRequestSharedService.GetRequestLocalityClassification(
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
            request.Model.AccompanyingCommercialParticipantsData?.LocalParticipantsCount ?? 0,
            request.Model.AccompanyingCommercialParticipantsData?.InternationalParticipantsCount ?? 0
        );
        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            AccompanyingCommercial.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = AccompanyingCommercial.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == AccompanyingCommercial.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = AccompanyingCommercial.NameEn;
        inbox.NameAr = AccompanyingCommercial.NameAr;
        inbox.ShortName = AccompanyingCommercial.NameEn;
        inbox.IsLocalEvent = AccompanyingCommercial.IsLocalEvent;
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
                RequestNumber = AccompanyingCommercial.RequestNumber,
                ServiceType = (ServiceType)AccompanyingCommercial.FKServiceId,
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

    private async Task removeAllSubLists(AccompanyingCommercial AccompanyingCommercial)
    {
        AccompanyingCommercialHallRepository.RemoveRange(AccompanyingCommercial.Halls);
        AccompanyingCommercialTargetGroupsRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialTargetGroups
        );
        AccompanyingCommercialTargetEntitiesRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialTargetEntities
        );
        AccompanyingCommercialInternationalPreviousEventLocationRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialInternationalPreviousEventLocation
        );
        AccompanyingCommercialLocalPreviousEventLocationRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialLocalPreviousEventLocation
        );
        AccompanyingCommercialSideEventRepository.RemoveRange(AccompanyingCommercial.AccompanyingCommercialSideEvent);
        AccompanyingCommercialExternalSpeakerRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialExternalSpeakers
        );
        AccompanyingCommercialInternalSpeakerRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialInternalSpeakers
        );
        AccompanyingCommercialParticipatingCountriesRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialParticipatingCountries
        );
        AccompanyingCommercialMediaCoverageLevelRepository.RemoveRange(
            AccompanyingCommercial.AccompanyingCommercialMediaCoverageLevels
        );

        AccompanyingCommercialProductRepository.RemoveRange(AccompanyingCommercial.AccompanyingCommercialProducts);

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == AccompanyingCommercial.RequestNumber
        );
        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateAccompanyingCommercialCommand request,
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
