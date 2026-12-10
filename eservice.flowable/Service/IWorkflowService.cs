using integration.Contracts;
using integration.Models;
using static core.Enum.Enum;

namespace integration.Service;

public interface IWorkflowService
{
    Task<string> StartApplicantRequestAsync(StartProcessRequestModel model, CancellationToken ct = default);
    Task CompleteApprovalTaskAsync(
        string taskId,
        Decision decision,
        string currentUserId,
        string role,
        ForcedReviewLevel? forcedReviewLevel,
        CancellationToken ct = default
    );

    Task FireMessageAsync(FireFlowableMessageContract fireFlowableMessageContract, CancellationToken ct = default);

    Task PickByTaskIdAsync(string taskId, string userId, CancellationToken cancellationToken = default);
    Task PickByProcessInstanceIdAsync(
        PickRequestContract pickRequestContract,
        CancellationToken cancellationToken = default
    );

    Task TakeDecicionByProcessInstanceIdAsync(
        TakeDecisionContract takeDecisionContract,
        CancellationToken cancellationToken = default
    );

    // False while the process waits on an event (e.g. the applicant completing requirements)
    Task<bool> HasActiveTaskAsync(string processInstanceId, CancellationToken cancellationToken = default);

    Task<string> GetAssigneeUserIdAsync(string processInstanceId, CancellationToken cancellationToken = default);
    Task<bool> GuranteeUserAssigneeAsync(
        string processInstanceId,
        string userId,
        CancellationToken cancellationToken = default
    );

    // False when none of the roles is senior enough for the current step (e.g. an employee on the manager step)
    Task<bool> CanRolesDecideOnCurrentTaskAsync(
        string processInstanceId,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default
    );

    Task<bool> GuranteeMessageExistAsync(
        FireFlowableMessageContract fireFlowableMessageContract,
        CancellationToken ct = default
    );

    Task AssignTaskToAsync(string userId, string processInstanceId, CancellationToken cancellationToken = default);

    Task UpdateVariableAsync(
        string processInstanceId,
        string name,
        object value,
        CancellationToken cancellationToken = default
    );
}
