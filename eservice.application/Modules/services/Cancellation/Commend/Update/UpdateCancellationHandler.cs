using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.CancellationRequest;
using core.Models.Services;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Commend.Update;

internal sealed class UpdateCancellationHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUserContext userContext,
    IGenericRepository<CancellationRequest> cancellationRepository,
    IGenericRepository<core.Entities.Master.Service> ServiceRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IWorkflowService workflowService,
    IUserProfileRepository userProfileRepository,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<UpdateCancellationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var cancellation = await HandleCancellationAsync(request, linkedAccount, cancellationToken);
        var inbox = await UpdateExistingInboxAsync(request, cancellation, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region send to workflow
        await SendToWorkflowAsync(inbox, cancellationToken);
        #endregion

        #region cron job
        await ApplicationInboxRequestResubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber, ExternalMessage= request.Model.MeetingRequestApprovalModel.ApplicantNotesOnRequest }
        );
        #endregion
        return await GetResponseAsync(inbox, cancellationToken);
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<CancellationRequest> HandleCancellationAsync(
        UpdateCancellationCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        return await UpdateExistingCancellationAsync(request, cancellationToken);
    }

    private async Task<CancellationRequest> UpdateExistingCancellationAsync(
        UpdateCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        var existingCancellation = await cancellationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.CancellationGeneralDataModel.RequestNumber,
            cancellationToken
        );

        mapper.Map(request.Model.MeetingRequestApprovalModel, existingCancellation);
        existingCancellation.CancellationReason = request.Model.CancellationGeneralDataModel.CancellationReason;
        existingCancellation.AttachmentUrl = request.Model.CancellationGeneralDataModel.AttachmentUrl;
        cancellationRepository.Update(existingCancellation);
        return existingCancellation;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        UpdateCancellationCommand request,
        CancellationRequest cancellation,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.CancellationGeneralDataModel.RequestNumber,
            cancellationToken
        );

        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        applicationInboxRequestRepository.Update(inbox);
        return inbox;
    }

    async Task<ApplicationRequestResponseModel> GetResponseAsync(
        ApplicationInboxRequest applicationInboxRequest,
        CancellationToken cancellationToken = default
    )
    {
        var applicant = await userProfileRepository.GetUserNamesAsync(userContext.ProfileId.Value, cancellationToken);
        var result = mapper.Map<ApplicationRequestResponseModel>(applicationInboxRequest);
        result.FullNameAr = applicant.FullNameAr;
        result.FullNameEn = applicant.FullNameEn;
        return result;
    }

    private async Task SendToWorkflowAsync(ApplicationInboxRequest inbox, CancellationToken cancellationToken = default)
    {
        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                MessageType = FlowableMessage.CitizenUpdated,
                ProcessInstanceId = inbox.ProcessInstanceId,
            }
        );
    }
}
