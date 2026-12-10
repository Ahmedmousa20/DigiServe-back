using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.CancellationRequest;
using core.Extensions;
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
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Commend.Create;

internal sealed class CreateCancellationHandler(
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
    ISchedulerFactory schedulerFactory,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateCancellationCommand, ApplicationRequestResponseModel>
{
    private bool _isGovernmentalAccount = false;

    public async Task<ApplicationRequestResponseModel> Handle(
        CreateCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        _isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            userContext.LinkedAccountId.Value,
            cancellationToken
        );
        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var cancellation = await HandleCancellationAsync(request, linkedAccount, cancellationToken);
        var inbox = await HandleApplicationInboxAsync(request, cancellation, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        #region cron job
        await ApplicationInboxRequestSubmittedJob.StartTrigger(
            schedulerFactory,
            new ApplicationInboxRequestJobData { RequestNumber = inbox.RequestNumber }
        );
        #endregion
        return await GetResponseAsync(inbox, cancellationToken);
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

    async Task StartWorkflowAsync(
        ApplicationInboxRequest applicationInboxRequest,
        CancellationToken cancellationToken = default
    )
    {

        var serviceType = ((ServiceType)applicationInboxRequest.FKServiceId);
        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                (
                    serviceType == ServiceType.Workshop
                    || serviceType == ServiceType.Lecture
                    || serviceType == ServiceType.Internship
                    || serviceType == ServiceType.Gathering
                )
                    ? true
                    : _isGovernmentalAccount,
                ((ServiceType)applicationInboxRequest.FKServiceId).ToString(),
                RequestProcessType.CancellationRequest
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
    }

    async Task SendToWorkflowAsync(ApplicationInboxRequest inbox, CancellationToken cancellationToken)
    {
        await workflowService.FireMessageAsync(
            new FireFlowableMessageContract()
            {
                MessageType = FlowableMessage.CitizenUpdated,
                ProcessInstanceId = inbox.ProcessInstanceId,
            }
        );
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<CancellationRequest> HandleCancellationAsync(
        CreateCancellationCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingCancellationAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingCancellationAsync(request, cancellationToken);
        }

        return await CreateNewCancellationAsync(request, linkedAccount, cancellationToken);
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateCancellationCommand request,
        CancellationRequest cancellation,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        if (await IsExistingRequestAsync(request, cancellationToken))
        {
            await RemoveDraftAsync(request, cancellationToken);
            return await UpdateExistingInboxAsync(request, cancellation, cancellationToken);
        }

        return await CreateNewInboxAsync(request, cancellation, linkedAccount, cancellationToken);
    }

    private async Task<bool> IsExistingRequestAsync(
        CreateCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.CancellationGeneralDataModel.RequestNumber.HasValue()
            && await applicationInboxRequestRepository.AnyAsync(
                x => x.RequestNumber == request.Model.CancellationGeneralDataModel.RequestNumber,
                cancellationToken
            );
    }

    private async Task<bool> IsExistingCancellationAsync(
        CreateCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        return request.Model.CancellationGeneralDataModel.RequestNumber.HasValue()
            && await cancellationRepository.AnyAsync(
                x => x.RequestNumber == request.Model.CancellationGeneralDataModel.RequestNumber,
                cancellationToken
            );
    }

    private async Task RemoveDraftAsync(CreateCancellationCommand request, CancellationToken cancellationToken)
    {
        var draft = await applicantDraftRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.CancellationGeneralDataModel.RequestNumber,
            cancellationToken
        );
        if (draft is not null)
            applicantDraftRepository.Remove(draft);
    }

    private async Task<CancellationRequest> UpdateExistingCancellationAsync(
        CreateCancellationCommand request,
        CancellationToken cancellationToken
    )
    {
        var existingCancellation = await cancellationRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.CancellationGeneralDataModel.RequestNumber,
            cancellationToken
        );

        mapper.Map(request.Model.MeetingRequestApprovalModel, existingCancellation);
        existingCancellation.CancellationReason = request.Model.CancellationGeneralDataModel.CancellationReason;
        cancellationRepository.Update(existingCancellation);
        return existingCancellation;
    }

    private async Task<CancellationRequest> CreateNewCancellationAsync(
        CreateCancellationCommand request,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var cancellation = new CancellationRequest
        {
            RequestNumber = (
                (ServiceType)request.Model.CancellationGeneralDataModel.FKServiceId
            ).GenerateRequestNumber(),
            ParentRequestNumber = request.Model.CancellationGeneralDataModel.ParentRequestNumber,
            CancellationReason = request.Model.CancellationGeneralDataModel.CancellationReason,
            AttachmentUrl = request.Model.CancellationGeneralDataModel.AttachmentUrl,
        };

        mapper.Map(request.Model.MeetingRequestApprovalModel, cancellation);
        await cancellationRepository.AddAsync(cancellation, cancellationToken);
        return cancellation;
    }

    private async Task<ApplicationInboxRequest> UpdateExistingInboxAsync(
        CreateCancellationCommand request,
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
        await SendToWorkflowAsync(inbox, cancellationToken);
        return inbox;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateCancellationCommand request,
        CancellationRequest cancellation,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var parentInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.CancellationGeneralDataModel.ParentRequestNumber,
            cancellationToken
        );

        var inbox = new ApplicationInboxRequest();

        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.Cancellation;
        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        var process = await enumValueRepository.GetByIdAsync(inbox.ProcessId, cancellationToken);
        var service = await ServiceRepository.FindByConditionAsync(
            x => x.Id == request.Model.CancellationGeneralDataModel.FKServiceId,
            cancellationToken
        );

        //mapper.Map(linkedAccount, inbox);
        inbox.ServiceNameAr = service.NameAr;
        inbox.ServiceNameEn = service.Name;
        inbox.NameAr = request.Model.CancellationGeneralDataModel.NameAr;
        inbox.NameEn = request.Model.CancellationGeneralDataModel.NameEn;
        inbox.ShortName = request.Model.CancellationGeneralDataModel.ShortName;
        inbox.RequestNumber = cancellation.RequestNumber;
        inbox.ParentRequestNumber = cancellation.ParentRequestNumber;
        inbox.StatusNameAr = status.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkCompanyId = userContext.CompanyId.Value;
        inbox.FKServiceId = service.Id;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            (ServiceType)request.Model.CancellationGeneralDataModel.FKServiceId,
            ApplicationProcessType.Cancellation,
            cancellationToken: cancellationToken
        );
        inbox.RequestNumber = cancellation.RequestNumber;

        inbox.ProcessNameAr = process.NameAr;
        inbox.ProcessNameEn = process.Name;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;
        //  Persist
        await StartWorkflowAsync(inbox, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );

        return inbox;
    }
}
