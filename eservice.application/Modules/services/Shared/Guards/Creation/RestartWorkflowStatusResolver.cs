using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.User;
using static core.Enum.Enum;

namespace services.Modules.services.Shared.Guards.Creation;

internal static class RestartWorkflowStatusResolver
{
    public static async Task<int> ResolveStatusIdAsync(
        string? currentAssigneeUserId,
        IUserRepository userRepository,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(currentAssigneeUserId))
            return (int)ApplicationRequestStatus.AwaitingLicenseEmployeeDecision;

        var (_, roles) = await userRepository.GetUserWithRolesByIdAsync(currentAssigneeUserId, cancellationToken);
        var roleNames = roles.Select(role => role.RoleName).ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (roleNames.Contains(RoleNames.GenManLicName))
            return (int)ApplicationRequestStatus.AwaitingGeneralManagerDecision;

        if (roleNames.Contains(RoleNames.ManLicName))
            return (int)ApplicationRequestStatus.AwaitingLicensingManagerDecision;

        return (int)ApplicationRequestStatus.AwaitingLicenseEmployeeDecision;
    }
}
