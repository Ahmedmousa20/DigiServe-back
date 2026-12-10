using core.Entities.services;
using Core.Models.Auth;
using services.Modules.services.Shared.Contracts;

namespace services.Modules.services.Shared.Guards.Creation;

public interface IApplicationInboxRequestCreationPolicyGuard
{
    Task<(
        ApplicationUser User,
        ApplicationRole Role,
        ApplicationInboxRequest Inbox
    )> GetAssigneeUserWithRoleForCreateModificationRequestAsync(
        string parentRequestNumber,
        CancellationToken cancellationToken = default
    );

    Task<(ApplicationUser User, ApplicationRole Role, ApplicationInboxRequest Inbox)> GetLowerRoleForRequestAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );

    Task SetAssigneeForRequestAsync(string requestNumber, CancellationToken cancellationToken = default);
    Task AssignRequestToLowestRoleByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    );
    Task<bool> CanStartWithLicenseIssuedDirectlyAsync(int linkedAccount, CancellationToken cancellationToken = default);
    Task<ApplicationInboxRequest> ResolveRequestStatusAsync(
        DirectLicenseIssueContract directLicenseIssueContract,
        CancellationToken cancellationToken = default
    );
    Task<bool> IsGovernmentalAccountAsync(int linkedAccount, CancellationToken cancellationToken = default);

    /// <summary>
    /// Throws when a modification request may not be created for <paramref name="parentRequestNumber"/>
    /// (another modification or a cancellation is still in progress, or the main request is no longer
    /// licensed). Same rules as the "Edit request" menu check (related-request-creation-approval).
    /// </summary>
    Task EnsureModificationRequestAllowedAsync(
        string parentRequestNumber,
        CancellationToken cancellationToken = default
    );
}
