using core.Entities.services;
using Core.Exceptions;
using core.Extensions;
using Core.Models.Auth;
using core.Models.SharedModels;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Lookup;
using infra.Repository.Modules.Orders;
using infra.Repository.Modules.Services.ApplicationRequests;
using infra.UserContext;
using Infrastructure.Interfaces;
using integration.Contracts;
using integration.Service;
using services.Modules.services.ApplicationInboxRequests.Queries.GuaranteeRequestApplicationByRequestNumber;
using services.Modules.services.Shared.Contracts;
using static core.Enum.Enum;

namespace services.Modules.services.Shared.Guards.Creation;

public sealed class ApplicationInboxRequestCreationPolicyGuard(
    IApplicationInboxRequestRepository applicationInboxRequestRepository,
    IUserRepository userRepository,
    IWorkflowService workflowService,
    IUnitOfWork unitOfWork,
    ILinkedAccountRepository linkedAccountRepository,
    IUserContext userContext,
    IStatusRepository statusRepository
) : IApplicationInboxRequestCreationPolicyGuard
{
    public async Task<(
        ApplicationUser User,
        ApplicationRole Role,
        ApplicationInboxRequest Inbox
    )> GetAssigneeUserWithRoleForCreateModificationRequestAsync(
        string parentRequestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var inboxLowerAssigneeRole = await GetLowerRoleForRequestAsync(parentRequestNumber, cancellationToken);

        return inboxLowerAssigneeRole;
    }

    public async Task<(
        ApplicationUser User,
        ApplicationRole Role,
        ApplicationInboxRequest Inbox
    )> GetLowerRoleForRequestAsync(string requestNumber, CancellationToken cancellationToken = default)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        if (inbox.EmployeeUserId.HasValue())
        {
            var employee = await userRepository.GetUserWithRolesByIdAsync(inbox.EmployeeUserId, cancellationToken);

            var lowerRole = employee
                .Roles.Select(x => x.RoleName)
                .Where(r => RoleNames.RoleRank.ContainsKey(r))
                .OrderBy(r => RoleNames.RoleRank[r])
                .First();

            return (employee.User, employee.Roles.Find(x => x.RoleName == lowerRole), inbox);
        }

        if (inbox.ManagerLicenceUserId.HasValue())
        {
            var manager = await userRepository.GetUserWithRolesByIdAsync(inbox.ManagerLicenceUserId, cancellationToken);
            var lowerRole = manager
                .Roles.Select(x => x.RoleName)
                .Where(r => RoleNames.RoleRank.ContainsKey(r))
                .OrderBy(r => RoleNames.RoleRank[r])
                .First();

            return (manager.User, manager.Roles.Find(x => x.RoleName == lowerRole), inbox);
        }

        if (inbox.GeneralManagerUserId.HasValue())
        {
            var generlaManager = await userRepository.GetUserWithRolesByIdAsync(
                inbox.GeneralManagerUserId,
                cancellationToken
            );
            var lowerRole = generlaManager
                .Roles.Select(x => x.RoleName)
                .Where(r => RoleNames.RoleRank.ContainsKey(r))
                .OrderBy(r => RoleNames.RoleRank[r])
                .First();

            return (generlaManager.User, generlaManager.Roles.Find(x => x.RoleName == lowerRole), inbox);
        }

        throw new InvalidOperationException("Can't find user for parent inbox");
    }

    public async Task SetAssigneeForRequestAsync(string requestNumber, CancellationToken cancellationToken = default)
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        if (
            !await applicationInboxRequestRepository.IsRequestHasAssigneeAsync(
                inbox.ParentRequestNumber,
                cancellationToken
            )
        )
            return;

        var userWithLowerRoleWithParentInbox = await GetAssigneeUserWithRoleForCreateModificationRequestAsync(
            inbox.ParentRequestNumber,
            cancellationToken
        );

        await workflowService.PickByProcessInstanceIdAsync(
            new PickRequestContract()
            {
                ProcessInstanceId = inbox.ProcessInstanceId,
                Role = userWithLowerRoleWithParentInbox.Role.RoleName,
                UserId = userWithLowerRoleWithParentInbox.User.Id.ToLower(),
                RequireLog = false,
            },
            cancellationToken
        );
    }

    public async Task AssignRequestToLowestRoleByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var inbox = await applicationInboxRequestRepository.FindByConditionAsync(
            x => x.RequestNumber == requestNumber,
            cancellationToken
        );

        if (inbox == null)
            return;

        var userWithLowerRoleWithParentInbox = await GetAssigneeUserWithRoleForCreateModificationRequestAsync(
            inbox.RequestNumber,
            cancellationToken
        );

        inbox.FkCurrentAssigneeUserId = userWithLowerRoleWithParentInbox.User.Id.ToLower();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await workflowService.AssignTaskToAsync(
            userWithLowerRoleWithParentInbox.User.Id.ToLower(),
            inbox.ProcessInstanceId,
            cancellationToken
        );
    }

    public async Task<bool> CanStartWithLicenseIssuedDirectlyAsync(
        int linkedAccount,
        CancellationToken cancellationToken = default
    )
    {
        var entityTypeId = await linkedAccountRepository.GetEntityTypeForLinkedAccountAsync(
            linkedAccount,
            cancellationToken
        );

        return entityTypeId == (int)EntityTypesEnum.Hotels;
    }

    public async Task<bool> IsGovernmentalAccountAsync(int linkedAccount, CancellationToken cancellationToken = default)
    {
        var entityTypeId = await linkedAccountRepository.GetEntityTypeForLinkedAccountAsync(
            linkedAccount,
            cancellationToken
        );

        return entityTypeId == (int)EntityTypesEnum.GovernmentalOrganization;
    }

    public async Task<ApplicationInboxRequest> ResolveRequestStatusAsync(
        DirectLicenseIssueContract directLicenseIssueContract,
        CancellationToken cancellationToken = default
    )
    {
        if (
            !await CanStartWithLicenseIssuedDirectlyAsync(userContext.LinkedAccountId.Value, cancellationToken)
            || !directLicenseIssueContract.IsAttendanceCountLessThanLimit()
        )
            return directLicenseIssueContract.ApplicationInboxRequest;

        switch ((ServiceType)directLicenseIssueContract.ApplicationInboxRequest.FKServiceId)
        {
            case ServiceType.Workshop:
            case ServiceType.Internship:
            case ServiceType.Gathering:
            case ServiceType.Lecture:
            case ServiceType.Informative:
            case ServiceType.Commercial:
            case ServiceType.Consumptive:
            case ServiceType.AccompanyingConsumptive:
            case ServiceType.AccompanyingCommercial:
            case ServiceType.Forum:
            case ServiceType.Conference:
            case ServiceType.Seminar:
                directLicenseIssueContract.ApplicationInboxRequest.FKStatusId = (int)
                    ApplicationRequestStatus.LicenseIssued;
                break;
        }
        var status = await statusRepository.GetByIdAsync(
            directLicenseIssueContract.ApplicationInboxRequest.FKStatusId,
            cancellationToken
        );
        directLicenseIssueContract.ApplicationInboxRequest.StatusNameAr = status.NameAr;
        directLicenseIssueContract.ApplicationInboxRequest.StatusNameEn = status.Name;
        return directLicenseIssueContract.ApplicationInboxRequest;
    }

    public async Task EnsureModificationRequestAllowedAsync(
        string parentRequestNumber,
        CancellationToken cancellationToken = default
    )
    {
        // Checked here because the pipeline ValidationBehavior is a no-op, so the Create*ModificationValidator
        // classes never run: without this, opening the edit page directly creates a second modification
        // while one is still under study.
        var result = await new GuaranteeRequestApplicationByRequestNumberValidator(
            applicationInboxRequestRepository
        ).ValidateAsync(
            new GuaranteeRequestApplicationByRequestNumberQuery(
                parentRequestNumber,
                ApplicationProcessType.Modification
            ),
            cancellationToken
        );

        if (!result.IsValid)
            throw new BusinessValidationException(result.Errors[0].ErrorMessage);
    }
}
