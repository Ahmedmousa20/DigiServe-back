using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.Services;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Helpers;
using integration.Service;
using MediatR;
using services.Modules.services.ServicesCalenders.Commands.CreateServicesCalender;
using services.Modules.services.ServicesCalenders.Commands.DeleteServicesCalenderByRequestNumber;
using Quartz;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Modules.services.Shared.ApplicationRequestShared;
using static core.Enum.Enum;
using core.Entities.services;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.Update;

public class UpdateConsumptiveHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Consumptive> ConsumptiveRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<ConsumptiveHall> ConsumptiveHallRepository,
    IGenericRepository<ConsumptiveTargetGroups> ConsumptiveTargetGroupsRepository,
    IGenericRepository<ConsumptiveDates> ConsumptiveDatesRepository,
    IGenericRepository<ConsumptiveLocalPreviousEventLocation> ConsumptiveLocalPreviousEventLocationRepository,
    IGenericRepository<ConsumptiveProduct> ConsumptiveProductRepository,
    IGenericRepository<ConsumptiveSideEvent> ConsumptiveSideEventRepository,
    IGenericRepository<ConsumptiveSponsors> ConsumptiveSponsorsRepository,
    IGenericRepository<ConsumptiveTargetEntities> ConsumptiveTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<ConsumptiveMediaCoverageLevel> ConsumptiveMediaCoverageLevelRepository,
    IGenericRepository<ConsumptiveAttendanceType> ConsumptiveAttendanceTypeRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateConsumptiveCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateConsumptiveCommand request,
        CancellationToken cancellationToken
    )
    {
        var Consumptive = (
            await ConsumptiveRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.ConsumptiveTargetGroups,
                x => x.ConsumptiveTargetEntities,
                x => x.ConsumptiveDates,
                x => x.ConsumptiveLocalPreviousEventLocation,
                x => x.ConsumptiveMediaCoverageLevels,
                x => x.ConsumptiveSponsors,
                x => x.ConsumptiveSideEvent,
                x => x.ConsumptiveProduct,
                x => x.ConsumptiveAttendanceType
            )
        ).FirstOrDefault();

        await removeAllSubLists(Consumptive);

        mapper.Map(request.Model.ConsumptiveAttendance, Consumptive);
        mapper.Map(request.Model.ConsumptiveOwnerAndStaff, Consumptive);
        mapper.Map(request.Model.ConsumptiveClassificationAndTitle, Consumptive);
        mapper.Map(request.Model.ConsumptivePlace, Consumptive);
        mapper.Map(request.Model.ConsumptiveDate, Consumptive);
        mapper.Map(request.Model.ConsumptiveParticipantsData, Consumptive);

        if (Consumptive.IsEventHeldOnSeparateDays == true)
        {
            Consumptive.IssueDateGregorian = null;
            Consumptive.IssueDateHijri = null;
            Consumptive.DueDateGregorian = null;
            Consumptive.DueDateHijri = null;
        }

        Consumptive.Halls.ToList().ForEach(h => h.Id = 0);
        Consumptive.Halls.ToList().ForEach(h => h.Hall = null);
        Consumptive.ConsumptiveTargetEntities.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveTargetGroups.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveDates.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveSideEvent.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveSponsors.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveProduct.ToList().ForEach(h => h.Id = 0);
        Consumptive.ConsumptiveAttendanceType.ToList().ForEach(h => h.Id = 0);

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            Consumptive.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = Consumptive.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == Consumptive.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = Consumptive.NameEn;
        inbox.NameAr = Consumptive.NameAr;
        inbox.ShortName = Consumptive.NameEn;
        // Keep the inbox period in sync with the edited request; the invoice for a continuous
        // reservation is priced from these columns, so a stale (or null) value here blocks it.
        inbox.IssueDateGregorian = Consumptive.IssueDateGregorian;
        inbox.DueDateGregorian = Consumptive.DueDateGregorian;
        inbox.IssueDateHijri = Consumptive.IssueDateHijri;
        inbox.DueDateHijri = Consumptive.DueDateHijri;
        inbox.Visible = true;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await SyncServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        #region change flowable variables
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsNeedCivilDefenseBeforeLicenseIssued,
            Consumptive.FKLocationCategoryId.HasValue
                && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                    Consumptive.FKLocationCategoryId.Value,
                    cancellationToken
                ),
            cancellationToken
        );
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsEventHeldOnSeparateDays,
            Consumptive.IsEventHeldOnSeparateDays.HasValue && Consumptive.IsEventHeldOnSeparateDays.Value,
            cancellationToken
        );
        #endregion

        #region cron job
        await ApplicationInboxRequestResubmittedJob.StartTrigger(
            schedulerFactory,
            new()
            {
                ActorUserId = userContext.UserId.Value,
                ApplicantUserId = userContext.UserId.Value,
                RequestNumber = Consumptive.RequestNumber,
                ServiceType = (ServiceType)Consumptive.FKServiceId,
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

    private async Task removeAllSubLists(Consumptive Consumptive)
    {
        ConsumptiveHallRepository.RemoveRange(Consumptive.Halls);
        ConsumptiveTargetGroupsRepository.RemoveRange(Consumptive.ConsumptiveTargetGroups);
        ConsumptiveTargetEntitiesRepository.RemoveRange(Consumptive.ConsumptiveTargetEntities);
        ConsumptiveDatesRepository.RemoveRange(Consumptive.ConsumptiveDates);
        ConsumptiveLocalPreviousEventLocationRepository.RemoveRange(Consumptive.ConsumptiveLocalPreviousEventLocation);
        ConsumptiveProductRepository.RemoveRange(Consumptive.ConsumptiveProduct);
        ConsumptiveSideEventRepository.RemoveRange(Consumptive.ConsumptiveSideEvent);
        ConsumptiveMediaCoverageLevelRepository.RemoveRange(Consumptive.ConsumptiveMediaCoverageLevels);
        ConsumptiveAttendanceTypeRepository.RemoveRange(Consumptive.ConsumptiveAttendanceType);

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == Consumptive.RequestNumber
        );
        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateConsumptiveCommand request,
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
