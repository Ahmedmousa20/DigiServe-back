using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.VisaAttestationsRequests;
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
using services.Modules.services.VisaAttestation.Command.Update;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Commend.Update;

internal sealed class UpdateVisaAttestationHandler(
    IUnitOfWork unitOfWork,
    IApplicantDraftRepository applicantDraftRepository,
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IMapper mapper,
    IUserContext userContext,
    IGenericRepository<VisaAttestationRequest> VisaAttestationRepository,
    IGenericRepository<core.Entities.Master.Service> ServiceRepository,
    IGenericRepository<EnumValue> enumValueRepository,
    IStatusRepository statusRepository,
    ILinkedAccountRepository linkedAccountRepository,
    IWorkflowService workflowService,
    IUserProfileRepository userProfileRepository,
    ISchedulerFactory schedulerFactory
) : IRequestHandler<UpdateVisaAttestationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        UpdateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var visaAttestation = await HandleVisaAttestationAsync(request, cancellationToken);
        var inbox = await UpdateExistingInboxAsync(request, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region send to workflow
        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                ProcessInstanceId = inbox.ProcessInstanceId,
                MessageType = FlowableMessage.CitizenUpdated,
            },
            cancellationToken
        );

        #endregion

        #region cron job
        //await ApplicationInboxRequestResubmittedJob.StartTrigger(
        //    schedulerFactory,
        //    new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber }
        //);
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

    private async Task<VisaAttestationRequest> HandleVisaAttestationAsync(
        UpdateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await UpdateExistingVisaAttestationAsync(request, cancellationToken);
    }

    private async Task<VisaAttestationRequest> UpdateExistingVisaAttestationAsync(
        UpdateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        var existingVisaAttestation = await VisaAttestationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.VisaAttestationModel.RequestNumber,
            cancellationToken
        );

        mapper.Map(request.Model.VisaAttestationRequestApprovalModel, existingVisaAttestation);
        existingVisaAttestation.VisasCount = request.Model.VisaAttestationModel.VisasCount;
        existingVisaAttestation.MinistryOfForeignAffairsRequestNumber = request
            .Model
            .VisaAttestationModel
            .MinistryOfForeignAffairsRequestNumber;
        existingVisaAttestation.Notes = request.Model.VisaAttestationModel.Notes;
        VisaAttestationRepository.Update(existingVisaAttestation);
        return existingVisaAttestation;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        UpdateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.VisaAttestationModel.RequestNumber,
            cancellationToken
        );

        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.Visible = true;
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
