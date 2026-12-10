using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using infra.Repository.Modules.Services.VisaAttestations;
using Infrastructure.Interfaces;
using integration.Models;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.Guards.Creation;

namespace services.Modules.services.VisaAttestation.Command.RestartWorkflow;

internal sealed record RestartVisaAttestationWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IGatheringRepository gatheringRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository,
    IVisaAttestationRepository visaAttestationRepository
) : IRequestHandler<RestartVisaAttestationWorkflowCommand>
{
    public async Task Handle(RestartVisaAttestationWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var userProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == inbox.CreationUserId,
            cancellationToken
        );

        var currentAssigneeUserId = inbox.FkCurrentAssigneeUserId;
        var statusId = await RestartWorkflowStatusResolver.ResolveStatusIdAsync(currentAssigneeUserId, userRepository, cancellationToken);
        var status = await statusRepository.GetByIdAsync(statusId, cancellationToken);

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            StartProcessRequestModel.CreateVisaProcess(
                inbox.RequestNumber,
                userProfile.FkUserId,
                userProfile.Id,
                inbox.Id,
                inbox.FkLinkedAccountId.Value
            ),
            cancellationToken
        );

        inbox.ProcessInstanceId = instanceProcessId;
        inbox.FKStatusId = status.Id;
        inbox.StatusNameAr = status.NameAr;
        inbox.StatusNameEn = status.Name;
        applicationInboxRequestRepository.Update(inbox);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(currentAssigneeUserId))
            await workflowService.AssignTaskToAsync(currentAssigneeUserId, instanceProcessId, cancellationToken);
    }
}
