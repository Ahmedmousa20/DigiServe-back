using AutoMapper;
using core.Entities.Services;
using core.Entities.Services.Exhibition.Informatives.New;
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

namespace services.Modules.services.Exhbition.Informatives.New.Commands.Update;

public class UpdateInformativeHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IGenericRepository<Informative> informativeRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IGenericRepository<InformativeHall> informativeHallRepository,
    IGenericRepository<InformativePaymentMethods> informativePaymentMethodsRepository,
    IGenericRepository<InformativeTargetGroups> informativeTargetGroupsRepository,
    IGenericRepository<ProductServiceType> productServiceTypeRepository,
    IGenericRepository<ServiceAttachment> serviceAttachmentRepository,
    IGenericRepository<InformativeMediaCoverageLevel> informativeMediaCoverageLevelRepository,
    ISchedulerFactory schedulerFactory,
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IApplicationRequestSharedService applicationRequestSharedService,
    IMediator mediator
) : IRequestHandler<UpdateInformativeCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateInformativeCommand request,
        CancellationToken cancellationToken
    )
    {
        var informative = (
            await informativeRepository.GetWithIncludesAndConditionAsync(
                x => x.Id == request.Model.Id,
                x => x.Halls,
                x => x.InformativeTargetGroups,
                x => x.ProductServiceType,
                x => x.InformativePaymentMethods,
                x => x.InformativeMediaCoverageLevels
            )
        ).FirstOrDefault();

        await removeAllSubLists(informative);

        mapper.Map(request.Model.InformativeAttendance, informative);
        mapper.Map(request.Model.InformativeEventManager, informative);
        mapper.Map(request.Model.InformativeMainData, informative);
        mapper.Map(request.Model.InformativePlace, informative);
        mapper.Map(request.Model.InformativeDate, informative);

        informative.Halls.ToList().ForEach(h => h.Id = 0);
        informative.Halls.ToList().ForEach(h => h.Hall = null);
        informative.InformativeTargetGroups.ToList().ForEach(h => h.Id = 0);
        informative.InformativePaymentMethods.ToList().ForEach(h => h.Id = 0);
        informative.ProductServiceType.ToList().ForEach(h => h.Id = 0);
        informative.InformativeMediaCoverageLevels.ToList().ForEach(h => h.Id = 0);
        MapFromModelUrlsToServiceAttachment(request.Model.ServiceAttachmentModel, informative.RequestNumber);

        informativeRepository.Update(informative);

        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = informative.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == informative.RequestNumber,
            cancellationToken
        );

        inbox.NameEn = informative.NameEn;
        inbox.NameAr = informative.NameAr;
        inbox.ShortName = informative.NameEn;
        inbox.Visible = true;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region services calender
        await SyncServicesCalenderAsync(request, inbox, cancellationToken);
        #endregion

        #region change flowable variables
        await workflowService.UpdateVariableAsync(
            inbox.ProcessInstanceId,
            FlowableConstants.Variables.IsNeedCivilDefenseBeforeLicenseIssued,
            informative.FKLocationCategoryId.HasValue
                && await applicationRequestSharedService.IsLocationCategoryTemporarySiteAsync(
                    informative.FKLocationCategoryId.Value,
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
                RequestNumber = informative.RequestNumber,
                ServiceType = (ServiceType)informative.FKServiceId,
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

    private async Task removeAllSubLists(Informative informative)
    {
        informativeHallRepository.RemoveRange(informative.Halls);
        productServiceTypeRepository.RemoveRange(informative.ProductServiceType);
        informativeTargetGroupsRepository.RemoveRange(informative.InformativeTargetGroups);
        informativePaymentMethodsRepository.RemoveRange(informative.InformativePaymentMethods);
        informativeMediaCoverageLevelRepository.RemoveRange(informative.InformativeMediaCoverageLevels);
        var files = await serviceAttachmentRepository.FindByConditionAsync(x =>
            x.RequestNumber == informative.RequestNumber
        );
        serviceAttachmentRepository.RemoveRange(files);
    }

    private void MapFromModelUrlsToServiceAttachment(
        ServiceAttachmentModel serviceAttachmentModel,
        string requestNumber
    )
    {
        var attachments = new List<ServiceAttachment>();

        //mapper.Map(serviceAttachmentModel, InformativeAttachments);
        //mapper.Map(model, InformativeAttachments);
        //serviceAttachmentRepository.AddRangeAsync(InformativeAttachments);

        foreach (var url in serviceAttachmentModel.Urls)
        {
            var attachment = new ServiceAttachment();
            attachment.AttachmentUrl = url;
            attachment.RequestNumber = requestNumber;

            attachments.Add(attachment);
        }

        serviceAttachmentRepository.AddRangeAsync(attachments);
    }

    /// <summary>
    /// تحديث مستندات روزنامة البوابة الإلكترونية للطلب: حذف القديم مع مرفقاته ثم إضافة الجديد إن وجد
    /// </summary>
    private async Task SyncServicesCalenderAsync(
        UpdateInformativeCommand request,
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
