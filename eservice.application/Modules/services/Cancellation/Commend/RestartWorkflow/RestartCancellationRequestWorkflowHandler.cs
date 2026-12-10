using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.Meetings.Gatherings.New;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Meetings.Gatherings.New.Commands.ReStartWorkflow;
using services.Modules.services.Shared.Guards.Creation;
using static core.Enum.Enum;

namespace services.Modules.services.Cancellation.Commend.RestartWorkflow;

internal sealed record RestartCancellationRequestWorkflowHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IStatusRepository statusRepository,
    IGatheringRepository gatheringRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard,
    IUnitOfWork unitOfWork,
    IUserProfileRepository userProfileRepository,
    IUserRepository userRepository
) : IRequestHandler<RestartGatheringWorkflowCommand>
{
    public async Task Handle(RestartGatheringWorkflowCommand request, CancellationToken cancellationToken)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var gathering = await gatheringRepository.FindByConditionAsync(
            x => x.RequestNumber == request.RequestNumber,
            cancellationToken
        );

        var isGovernmentalAccount = await applicationInboxRequestCreationPolicyGuard.IsGovernmentalAccountAsync(
            gathering.FKLinkedAccountId,
            cancellationToken
        );

        var applicantProfile = await userProfileRepository.FindByConditionAsync(
            x => x.Id == gathering.CreationUserId,
            cancellationToken
        );

        var currentAssigneeUserId = inbox.FkCurrentAssigneeUserId;
        var statusId = await RestartWorkflowStatusResolver.ResolveStatusIdAsync(currentAssigneeUserId, userRepository, cancellationToken);
        var status = await statusRepository.GetByIdAsync(statusId, cancellationToken);

        var instanceProcessId = await workflowService.StartApplicantRequestAsync(
            new(
                inbox.Id,
                gathering.FKLinkedAccountId,
                applicantProfile.Id,
                inbox.RequestNumber,
                applicantProfile.FkUserId,
                isGovernmentalAccount,
                ((ServiceType)inbox.FKServiceId).ToString(),
                RequestProcessType.New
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
