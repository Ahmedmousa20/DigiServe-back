using core.Extensions;
using core.Models.SharedModels;
using FluentValidation;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using integration.Service;
using services.Modules.services.ApplicationInboxRequests.Queries.GetByRequestNumber;
using Services.Error;
using static core.Enum.Enum;

namespace services.Modules.services.ApplicationInboxRequests.Commands.Pick;

public sealed class PickApplicationInboxRequestValidator : AbstractValidator<PickApplicationInboxRequestCommand>
{
    public PickApplicationInboxRequestValidator(
        IApplicationInboxRequestRepository applicationInboxRequestRepository,
        IRoleRepository roleRepository,
        IUserContext userContext,
        IUserRepository userRepository,
        IWorkflowService workflowService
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
                async (req, cancellation) =>
                {
                    var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
                        x => x.RequestNumber == req.RequestNumber,
                        cancellation
                    );

                    var userWithRoles = await userRepository.GetUserWithRolesByIdAsync(
                        userContext.UserId.Value,
                        cancellation
                    );
                    var userRoleNames = userWithRoles.Roles.Select(r => r.RoleName).ToList();

                    var userRank = userRoleNames
                        .Select(r => RoleNames.RoleRank.TryGetValue(r, out var rank) ? rank : 0)
                        .DefaultIfEmpty(0)
                        .Max();

                    var assignedUserId = await workflowService.GetAssigneeUserIdAsync(inbox.ProcessInstanceId);

                    if (!assignedUserId.HasValue())
                        return true;

                    if (assignedUserId == userContext.UserId.Value)
                        return true;

                    var assignedUser = await userRepository.GetUserWithRolesByIdAsync(assignedUserId, cancellation);
                    var assignedRoles = assignedUser.Roles.Select(r => r.RoleName);
                    var assignedRank = assignedRoles
                        .Select(r => RoleNames.RoleRank.TryGetValue(r, out var rank) ? rank : 0)
                        .DefaultIfEmpty(0)
                        .Max();

                    return userRank >= assignedRank;
                }
            )
            .WithMessage(
                ErrorMessages.CAN_NOT_PICK_REQUEST_BECAUSE_IT_WAS_PICKED_VIA_OTHER_HOSHER_ROLE_OR_YOU_PICKED_IT_TIME
            );
    }
}
