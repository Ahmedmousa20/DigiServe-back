using AutoMapper;
using core.Entities.Accounts;
using Core.Entities.Admin.Setting;
using core.Entities.services;
using core.Entities.Services.VisaAttestationsRequests;
using core.Extensions;
using core.Models.Services;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicantDrafts;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Models;
using integration.Service;
using MediatR;
using Quartz;
using services.CronJobs.ApplicationInboxRequests;
using services.CronJobs.ApplicationInboxRequests.Jobs;
using services.Modules.services.Shared.Guards.Creation;
using services.Modules.services.VisaAttestation.Command.Create;
using static core.Enum.Enum;

namespace services.Modules.services.VisaAttestation.Commend.Create;

internal sealed class CreateVisaAttestationHandler(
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
    ISchedulerFactory schedulerFactory,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IApplicationNumberService applicationNumberService
) : IRequestHandler<CreateVisaAttestationCommand, ApplicationRequestResponseModel>
{
    public async Task<ApplicationRequestResponseModel> Handle(
        CreateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken);

        var linkedAccount = await GetLinkedAccountAsync(cancellationToken);
        var VisaAttestation = await HandleVisaAttestationAsync(request, cancellationToken);
        var inbox = await HandleApplicationInboxAsync(request, VisaAttestation, linkedAccount, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        #region workflow
        await StartWorkflowAsync(inbox, cancellationToken);
        #endregion

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );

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
        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            StartProcessRequestModel.CreateVisaProcess(
                applicationInboxRequest.RequestNumber,
                userContext.UserId.Value,
                userContext.ProfileId.Value,
                applicationInboxRequest.Id,
                userContext.LinkedAccountId.Value
            )
        );
        applicationInboxRequest.ProcessInstanceId = instanceProcessId;
    }

    private async Task<LinkedAccount> GetLinkedAccountAsync(CancellationToken cancellationToken)
    {
        return await linkedAccountRepository.GetWithEntityByIdAsync(
            userContext.LinkedAccountId!.Value,
            cancellationToken
        );
    }

    private async Task<VisaAttestationRequest> HandleVisaAttestationAsync(
        CreateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        return await CreateNewVisaAttestationAsync(request, cancellationToken);
    }

    private async Task<ApplicationInboxRequest> HandleApplicationInboxAsync(
        CreateVisaAttestationCommand request,
        VisaAttestationRequest VisaAttestation,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        return await CreateNewInboxAsync(request, VisaAttestation, linkedAccount, cancellationToken);
    }

    private async Task<VisaAttestationRequest> CreateNewVisaAttestationAsync(
        CreateVisaAttestationCommand request,
        CancellationToken cancellationToken
    )
    {
        var VisaAttestation = new VisaAttestationRequest
        {
            RequestNumber = ((ServiceType)request.Model.VisaAttestationModel.FKServiceId).GenerateRequestNumber(),
            ParentRequestNumber = request.Model.VisaAttestationModel.ParentRequestNumber,
            MinistryOfForeignAffairsRequestNumber = request
                .Model
                .VisaAttestationModel
                .MinistryOfForeignAffairsRequestNumber,
            VisasCount = (int)request.Model.VisaAttestationModel.VisasCount,
            Notes = request.Model.VisaAttestationModel.Notes,
        };

        mapper.Map(request.Model.VisaAttestationRequestApprovalModel, VisaAttestation);
        await VisaAttestationRepository.AddAsync(VisaAttestation, cancellationToken);
        return VisaAttestation;
    }

    private async Task<ApplicationInboxRequest> CreateNewInboxAsync(
        CreateVisaAttestationCommand request,
        VisaAttestationRequest VisaAttestation,
        LinkedAccount linkedAccount,
        CancellationToken cancellationToken
    )
    {
        var parentInbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.Model.VisaAttestationModel.ParentRequestNumber,
            cancellationToken
        );

        var inbox = new ApplicationInboxRequest();

        inbox.FKStatusId = (int)ApplicationRequestStatus.PendingRequestSelection;
        inbox.ProcessId = (int)ApplicationProcessType.VisaAttestation;
        var status = await statusRepository.GetByIdAsync(inbox.FKStatusId, cancellationToken);
        var process = await enumValueRepository.GetByIdAsync(inbox.ProcessId, cancellationToken);
        var service = await ServiceRepository.FindByConditionAsync(
            x => x.Id == request.Model.VisaAttestationModel.FKServiceId,
            cancellationToken
        );

        //mapper.Map(linkedAccount, inbox);
        inbox.ServiceNameAr = service.NameAr;
        inbox.ServiceNameEn = service.Name;
        inbox.NameAr = parentInbox.NameAr;
        inbox.NameEn = parentInbox.NameEn;
        inbox.ShortName = parentInbox.ShortName;
        inbox.RequestNumber = VisaAttestation.RequestNumber;
        inbox.ParentRequestNumber = VisaAttestation.ParentRequestNumber;
        inbox.StatusNameAr = status.NameAr;
        inbox.EntityEn = linkedAccount.EntityType.Name;
        inbox.EntityAr = linkedAccount.EntityType.NameAr;
        inbox.StatusNameEn = status.Name;
        inbox.FkCompanyId = userContext.CompanyId.Value;
        inbox.FKServiceId = service.Id;
        inbox.ApplicationNumber = await applicationNumberService.NextAsync(
            (ServiceType)request.Model.VisaAttestationModel.FKServiceId,
            ApplicationProcessType.VisaAttestation,
            cancellationToken: cancellationToken
        );
        inbox.RequestNumber = VisaAttestation.RequestNumber;

        inbox.ProcessNameAr = process.NameAr;
        inbox.ProcessNameEn = process.Name;
        inbox.EntityTypeId = linkedAccount.EntityType.Id;
        inbox.ProcessInstanceId = Guid.NewGuid().ToString();
        inbox.FkLinkedAccountId = userContext.LinkedAccountId.Value;
        //  Persist
        //await StartWorkflowAsync(inbox, cancellationToken);
        await applicationInboxRequestRepository.AddAsync(inbox, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        //await applicationInboxRequestCreationPolicyGuard.SetAssigneeForRequestAsync(
        //    inbox.RequestNumber,
        //    cancellationToken
        //);

        return inbox;
    }
}
