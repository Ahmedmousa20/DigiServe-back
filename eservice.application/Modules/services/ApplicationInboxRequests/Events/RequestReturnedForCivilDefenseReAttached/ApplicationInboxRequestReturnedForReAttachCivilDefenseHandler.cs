using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.Repository.Modules.Services.RequestActionLogs;
using Infrastructure.Interfaces;
using integration.Service;
using MediatR;
using services.Modules.services.Shared.Guards.Creation;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestReturnedForCivilDefenseReAttached;

internal class ApplicationInboxRequestReturnedForReAttachCivilDefenseHandler(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserProfileRepository userProfileRepository,
    IRequestActionLogRepository requestActionLogRepository,
    IUnitOfWork unitOfWork,
    IRoleRepository roleRepository,
    IWorkflowService workflowService,
    IApplicationInboxRequestCreationPolicyGuard applicationInboxRequestCreationPolicyGuard
) : INotificationHandler<ApplicationInboxRequestReturnedForReAttachCivilDefenseEvent>
{
    public async Task Handle(
        ApplicationInboxRequestReturnedForReAttachCivilDefenseEvent notification,
        CancellationToken cancellationToken
    )
    {
        await applicationInboxRequestCreationPolicyGuard.AssignRequestToLowestRoleByRequestNumberAsync(
            notification.RequestNumber,
            cancellationToken
        );
    }
}
