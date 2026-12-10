using core.Models.SharedModels;
using FluentValidation;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumber;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.AssignToEmployee;

public sealed class AssignApplicationInboxRequestToEmployeeValidator
    : AbstractValidator<AssignApplicationInboxRequestToEmployeeCommand>
{
    public AssignApplicationInboxRequestToEmployeeValidator(
        IUserContext userContext,
        IRoleRepository roleRepository,
        IUserRepository userRepository,
        IApplicationInboxRequestRepository applicationInboxRequestRepository
    )
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => new GetApplicationInboxRequestByRequestNumberQuery(x.RequestNumber))
            .SetValidator(new GetApplicationInboxRequestByRequestNumberValidator(applicationInboxRequestRepository));

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await applicationInboxRequestRepository.AnyAsync(
                        x =>
                            x.RequestNumber == req.RequestNumber
                            && x.FKStatusId != (int)ApplicationRequestStatus.LicenseIssued
                            && x.FKStatusId != (int)ApplicationRequestStatus.RequestRejected,
                        ct
                    );
                }
            );

        RuleFor(x => x)
            .MustAsync(
                async (req, ct) =>
                {
                    return await userRepository.AnyAsync(x => x.Id.ToLower() == req.UserId.ToLower(), ct);
                }
            )
            .WithMessage(ErrorMessages.UserNotFound);

        RuleFor(x => x)
            .MustAsync(
                async (cmd, ct) =>
                {
                    var currentUserWithRoles = await userRepository.GetUserWithRolesByIdAsync(
                        userContext.UserId.Value,
                        ct
                    );

                    var currentRoleNames = currentUserWithRoles
                        .Roles.Select(r => r.RoleName)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList();

                    var currentRank = GetHighestRank(currentRoleNames);

                    var targetUserWithRoles = await userRepository.GetUserWithRolesByIdAsync(cmd.UserId.ToLower(), ct);

                    var targetRoleNames = targetUserWithRoles
                        .Roles.Select(r => r.RoleName)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList();

                    var targetRank = GetHighestRank(targetRoleNames);

                    var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
                        x => x.RequestNumber == cmd.RequestNumber,
                        ct
                    );

                    if (inbox is null)
                        return false;

                    string? currentAssigneeUserId =
                        inbox.GeneralManagerUserId ?? inbox.ManagerLicenceUserId ?? inbox.EmployeeUserId;

                    var currentAssigneeRoleRank = 0;

                    if (!string.IsNullOrEmpty(currentAssigneeUserId))
                    {
                        var assigneeWithRoles = await userRepository.GetUserWithRolesByIdAsync(
                            currentAssigneeUserId.ToLower(),
                            ct
                        );

                        var assigneeRoleNames = assigneeWithRoles
                            .Roles.Select(r => r.RoleName)
                            .Where(n => !string.IsNullOrWhiteSpace(n))
                            .ToList();

                        currentAssigneeRoleRank = GetHighestRank(assigneeRoleNames);
                    }

                    if (currentRank == Rank(RoleNames.EmpLic))
                        return false;

                    if (currentRank < Rank(RoleNames.ManLic))
                        return false;

                    if (targetRank == 0)
                        return false;

                    if (targetRank > currentRank)
                        return false;

                    if (currentAssigneeRoleRank > 0)
                    {
                        if (
                            currentAssigneeRoleRank == Rank(RoleNames.GenManLic)
                            && currentRank != Rank(RoleNames.GenManLic)
                        )
                        {
                            return false;
                        }

                        if (currentAssigneeRoleRank == Rank(RoleNames.ManLic) && currentRank < Rank(RoleNames.ManLic))
                        {
                            return false;
                        }
                    }

                    return true;
                }
            )
            .WithMessage(ErrorMessages.YOU_HAVE_NOT_ROLE_TO_PICK_REQUEST_FOR_MANAGER);
    }

    private int GetHighestRank(IEnumerable<string> roleNames)
    {
        return roleNames
            .Select(r => RoleNames.RoleRank.TryGetValue(r, out var rank) ? rank : 0)
            .DefaultIfEmpty(0)
            .Max();
    }

    private int Rank(string roleName) => RoleNames.RoleRank.TryGetValue(roleName, out var rank) ? rank : 0;
}
