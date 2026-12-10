using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Commercials.New;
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

namespace services.Modules.services.Exhbition.Commercials.New.Commands.Update;

public class UpdateCommercialHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Commercial> commercialRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<CommercialHall> commercialHallRepository,
    IGenericRepository<CommercialTargetGroups> commercialTargetGroupsRepository,
    IGenericRepository<CommercialInternationalPreviousEventLocation> commercialInternationalPreviousEventLocationRepository,
    IGenericRepository<CommercialLocalPreviousEventLocation> commercialLocalPreviousEventLocationRepository,
    IGenericRepository<CommercialProduct> commercialProductRepository,
    IGenericRepository<CommercialSideEvent> commercialSideEventRepository,
    IGenericRepository<CommercialSponsors> commercialSponsorsRepository,
    IGenericRepository<CommercialTargetEntities> commercialTargetEntitiesRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<CommercialMediaCoverageLevel> commercialMediaCoverageLevelRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateCommercialCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateCommercialCommand request,
        CancellationToken cancellationToken
    )
    {
        var commercial = (
            await commercialRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.CommercialTargetGroups,
                x => x.CommercialTargetEntities,
                x => x.CommercialInternationalPreviousEventLocation,
                x => x.CommercialLocalPreviousEventLocation,
                x => x.CommercialMediaCoverageLevels,
                x => x.CommercialSponsors,
                x => x.CommercialSideEvent,
                x => x.CommercialProduct
            )
        ).FirstOrDefault();

        await removeAllSubLists(commercial);

        mapper.Map(request.Model.CommercialAttendance, commercial);
        mapper.Map(request.Model.CommercialOwnerAndStaff, commercial);
        mapper.Map(request.Model.CommercialClassificationAndTitle, commercial);
        mapper.Map(request.Model.CommercialPlace, commercial);
        mapper.Map(request.Model.CommercialDate, commercial);
        mapper.Map(request.Model.CommercialParticipantsData, commercial);

        commercial.Halls.ToList().ForEach(h => h.Id = 0);
        commercial.Halls.ToList().ForEach(h => h.Hall = null);
        commercial.CommercialTargetEntities.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialTargetGroups.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialInternationalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialLocalPreviousEventLocation.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialSideEvent.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialSponsors.ToList().ForEach(h => h.Id = 0);
        commercial.CommercialProduct.ToList().ForEach(h => h.Id = 0);

        applicationRequestSharedService.MapFromModelUrlsToServiceAttachment(
            request.Model.ServiceAttachmentModel,
            commercial.RequestNumber
        );

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = commercial.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == commercial.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = commercial.NameEn;
        inbox.NameAr = commercial.NameAr;
        inbox.ShortName = commercial.NameEn;
        inbox.Visible = true;

        #region set event is local or international
        var totalParticipants = commercial.InternationalParticipantsCount + commercial.LocalParticipantsCount;
        var totalAttendees = commercial.InternationalAttendeesNumber + commercial.LocalAttendeesNumber;
        if (
            commercial.InternationalParticipantsCount >= totalParticipants * 0.10
            || commercial.InternationalAttendeesNumber >= totalAttendees * 0.10
        )
        {
            commercial.IsLocalEvent = false;
        }
        else
        {
            commercial.IsLocalEvent = true;
        }
        #endregion

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await SyncServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        #region change flowable variables
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsNeedCivilDefenseBeforeLicenseIssued,
            commercial.FKLocationCategoryId.HasValue
                && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                    commercial.FKLocationCategoryId.Value,
                    cancellationToken
                ),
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
                RequestNumber = commercial.RequestNumber,
                ServiceType = (ServiceType)commercial.FKServiceId,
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

    private async Task removeAllSubLists(Commercial commercial)
    {
        commercialHallRepository.RemoveRange(commercial.Halls);
        commercialTargetGroupsRepository.RemoveRange(commercial.CommercialTargetGroups);
        commercialTargetEntitiesRepository.RemoveRange(commercial.CommercialTargetEntities);
        commercialInternationalPreviousEventLocationRepository.RemoveRange(
            commercial.CommercialInternationalPreviousEventLocation
        );
        commercialLocalPreviousEventLocationRepository.RemoveRange(commercial.CommercialLocalPreviousEventLocation);
        commercialProductRepository.RemoveRange(commercial.CommercialProduct);
        commercialSideEventRepository.RemoveRange(commercial.CommercialSideEvent);
        commercialMediaCoverageLevelRepository.RemoveRange(commercial.CommercialMediaCoverageLevels);

        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == commercial.RequestNumber
        );
        serviceAttachmentRepository.RemoveRange(files);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateCommercialCommand request,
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
