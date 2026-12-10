using core.Extensions;
using core.Models.SharedModels;
using integration.Client;
using integration.Configuration;
using integration.Contracts;
using integration.Helpers;
using integration.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static core.Enum.Enum;

namespace integration.Service;

public class WorkflowService : IWorkflowService
{
    private readonly IFlowableClient _flowable;
    private readonly FlowableConfiguration _flowableConfiguration;
    private readonly ILogger<WorkflowService> _logger;

    public WorkflowService(
        IFlowableClient flowable,
        IOptions<FlowableConfiguration> flowableConfiguration,
        ILogger<WorkflowService> logger
    )
    {
        _flowable = flowable;
        _flowableConfiguration = flowableConfiguration.Value;
        _logger = logger;
    }

    public async Task<string> StartApplicantRequestAsync(StartProcessRequestModel model, CancellationToken ct = default)
    {
        var processDefinitionKey = model.RequestProcessType switch
        {
            RequestProcessType.New => _flowableConfiguration.NewProcessDefinitionKey,
            RequestProcessType.ModificationRequest => _flowableConfiguration.ModificationProcessDefinitionKey,
            RequestProcessType.CancellationRequest => _flowableConfiguration.CancellationProcessDefinitionKey,
            RequestProcessType.VisaAttestationRequest => _flowableConfiguration.VisaProcessDefinitionKey,
        };
        var payload = new StartProcessInstancePayloadModel
        {
            ProcessDefinitionKey = processDefinitionKey,
            Variables = model.GetVariablesToStartProcess(model.ServiceType),
        };
        var processInstanceId = await _flowable.StartProcessAsync(payload, ct);

        return processInstanceId;
    }

    public async Task CompleteApprovalTaskAsync(
        string taskId,
        Decision decision,
        string currentUserId,
        string role,
        ForcedReviewLevel? forcedReviewLevel,
        CancellationToken ct = default
    )
    {
        var payload = new CompleteTaskPayloadModel
        {
            Variables = new List<FlowableVariableModel>
            {
                new() { Name = "decision", Value = decision.ToString() },
                new() { Name = "currentAssigneeUserId", Value = currentUserId },
                new() { Name = "currentAssigneeRole", Value = role },
                new()
                {
                    Name = "forcedReviewLevel",
                    Value = forcedReviewLevel.HasValue ? forcedReviewLevel.ToString() : string.Empty,
                },
            },
        };

        if (forcedReviewLevel.HasValue)
        {
            payload.Variables.Add(
                new FlowableVariableModel()
                {
                    Name = FlowableConstants.Variables.ReturnAssignee,
                    Type = "string",
                    Value = currentUserId,
                }
            );
        }
        await _flowable.CompleteTaskAsync(taskId, currentUserId, payload, ct);
    }

    public async Task TakeDecicionByProcessInstanceIdAsync(
        TakeDecisionContract takeDecisionContract,
        CancellationToken cancellationToken = default
    )
    {
        var task = await GetTaskByProcessInstanceIdAsync(takeDecisionContract.ProcessInstanceId, cancellationToken);
        var payload = new CompleteTaskPayloadModel
        {
            Variables = new List<FlowableVariableModel>
            {
                new() { Name = "decision", Value = takeDecisionContract.Decision.ToString() },
                new() { Name = "lastAssigneeUserId", Value = takeDecisionContract.UserId },
                new() { Name = "lastAssigneeRole", Value = takeDecisionContract.Role },
                new()
                {
                    Name = "isFinal",
                    Value = takeDecisionContract.FinalDecision,
                    Type = "boolean",
                },
                new()
                {
                    Name = "forcedReviewLevel",
                    Value = takeDecisionContract.ForcedReviewLevel.HasValue
                        ? takeDecisionContract.ToString()
                        : string.Empty,
                },
                new() { Name = "internalMessage", Value = takeDecisionContract.InternalMessage },
                new() { Name = "externalMessage", Value = takeDecisionContract.ExternalMessage },
                new()
                {
                    Name = "requireLog",
                    Value = true,
                    Type = "boolean",
                },
                new() { Name = "currentAssigneeRole", Value = takeDecisionContract.ActorRole },
                new() { Name = "currentAssigneeUserId", Value = takeDecisionContract.ActorUserId },
            },
        };
        await _flowable.CompleteTaskAsync(task.Id, takeDecisionContract.UserId, payload, cancellationToken);
    }

    public async Task PickByProcessInstanceIdAsync(
        PickRequestContract pickRequestContract,
        CancellationToken cancellationToken = default
    )
    {
        var task = await GetTaskByProcessInstanceIdAsync(pickRequestContract.ProcessInstanceId, cancellationToken);

        if (!task.HasValue())
        {
            // No active user task right now (e.g. process is parked waiting on civil defense/citizen update/payment).
            // Still record who should get the next task, since its flowable:assignee expression reads this variable.
            await _flowable.UpdateProcessInstanceVariableAsync(
                pickRequestContract.ProcessInstanceId,
                new FlowableVariableModel
                {
                    Name = FlowableConstants.Variables.ReturnAssignee,
                    Value = pickRequestContract.UserId,
                },
                cancellationToken
            );
            return;
        }

        var lastAssigneeRole = await _flowable.GetProcessVariableByProcessInstance(
            pickRequestContract.ProcessInstanceId,
            FlowableConstants.Variables.LastAssigneeRole,
            cancellationToken
        );

        var payload = new CompleteTaskPayloadModel
        {
            Variables = new List<FlowableVariableModel>
            {
                new() { Name = "decision", Value = Decision.Pick.ToString() },
                new() { Name = "lastAssigneeUserId", Value = pickRequestContract.UserId },
                new() { Name = "lastAssigneeRole", Value = pickRequestContract.Role },
                new()
                {
                    Name = "requireLog",
                    Value = pickRequestContract.RequireLog,
                    Type = "boolean",
                },
                new()
                {
                    Name = "isFinal",
                    Value = false,
                    Type = "boolean",
                },
                new() { Name = "forcedReviewLevel", Value = string.Empty },
                new()
                {
                    Name = "returnedAfterModification",
                    Value = pickRequestContract.ReturnedAfterModification,
                    Type = "boolean",
                },
                new()
                {
                    Name = "returnedForModification",
                    Value = pickRequestContract.ReturnedForModification,
                    Type = "boolean",
                },
                new() { Name = "internalMessage", Value = pickRequestContract.InternalMessage },
                new() { Name = "externalMessage", Value = pickRequestContract.ExternalMessage },
                new() { Name = "currentAssigneeRole", Value = pickRequestContract.ActorRole },
                new() { Name = "currentAssigneeUserId", Value = pickRequestContract.ActorUserId },
            },
        };
        await _flowable.CompleteTaskAsync(task.Id, pickRequestContract.UserId, payload, cancellationToken);
        await PickByProcessInstanceIdAsync(
            pickRequestContract.ProcessInstanceId,
            pickRequestContract.UserId,
            cancellationToken
        );
    }

    public Task FireMessageAsync(
        FireFlowableMessageContract fireFlowableMessageContract,
        CancellationToken cancellationToken = default
    )
    {
        return _flowable.SendMessageAsync(
            fireFlowableMessageContract.MessageType.ToString(),
            fireFlowableMessageContract.ProcessInstanceId,
            cancellationToken
        );
    }

    public Task PickByTaskIdAsync(string taskId, string userId, CancellationToken cancellationToken = default) =>
        _flowable.AssignTaskByIdAsync(taskId, userId, cancellationToken);

    public async Task AssignTaskToAsync(
        string userId,
        string processInstanceId,
        CancellationToken cancellationToken = default
    )
    {
        var task = await _flowable.GetTaskByProcessInstanceIdAsync(processInstanceId, cancellationToken);
        await _flowable.AssignTaskByIdAsync(task.Id, userId, cancellationToken);
    }

    public async Task PickByProcessInstanceIdAsync(
        string processInstanceId,
        string userId,
        CancellationToken cancellationToken = default
    )
    {
        await _flowable.AssignTaskByInstanceIdAsync(processInstanceId, userId, cancellationToken);
        // Keep returnAssignee in sync so a later self-loop/return defaults to this assignee too.
        await _flowable.UpdateProcessInstanceVariableAsync(
            processInstanceId,
            new FlowableVariableModel { Name = FlowableConstants.Variables.ReturnAssignee, Value = userId },
            cancellationToken
        );
    }

    private Task<FlowableTaskModel> GetTaskByProcessInstanceIdAsync(
        string processInstanceId,
        CancellationToken cancellationToken = default
    ) => _flowable.GetTaskByProcessInstanceIdAsync(processInstanceId, cancellationToken);

    public async Task<bool> HasActiveTaskAsync(string processInstanceId, CancellationToken cancellationToken = default)
    {
        var task = await _flowable.GetTaskByProcessInstanceIdAsync(processInstanceId, cancellationToken);
        return task.HasValue();
    }

    public async Task<string> GetAssigneeUserIdAsync(
        string processInstanceId,
        CancellationToken cancellationToken = default
    )
    {
        var task = await _flowable.GetTaskByProcessInstanceIdAsync(processInstanceId, cancellationToken);
        return task?.Assignee;
    }

    public async Task<bool> GuranteeUserAssigneeAsync(
        string processInstanceId,
        string userId,
        CancellationToken cancellationToken = default
    )
    {
        var currentAssigneeUserId = await GetAssigneeUserIdAsync(processInstanceId, cancellationToken);
        return currentAssigneeUserId == userId;
    }

    // Lowest licensing role that may decide on a review step. Steps not listed are open to every licensing role.
    // Needed because being the assignee is not enough: after the applicant resubmits, the workflow's
    // returnAssignee variable also assigns the manager steps to the employee who returned the request.
    private static readonly Dictionary<string, string> MinimumRoleByTask = new()
    {
        [FlowableConstants.TaskDefinitionKeys.LicenseManagerReview] = RoleNames.ManLicName,
        [FlowableConstants.TaskDefinitionKeys.GeneralManagerReview] = RoleNames.GenManLicName,
    };

    public async Task<bool> CanRolesDecideOnCurrentTaskAsync(
        string processInstanceId,
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default
    )
    {
        var task = await _flowable.GetTaskByProcessInstanceIdAsync(processInstanceId, cancellationToken);
        if (
            task?.TaskDefinitionKey is null
            || !MinimumRoleByTask.TryGetValue(task.TaskDefinitionKey, out var minimumRole)
        )
            return true;

        var minimumRank = RoleNames.RoleRank[minimumRole];
        return roleNames.Any(role => RoleNames.RoleRank.TryGetValue(role, out var rank) && rank >= minimumRank);
    }

    public Task<bool> GuranteeMessageExistAsync(
        FireFlowableMessageContract fireFlowableMessageContract,
        CancellationToken ct = default
    )
    {
        return _flowable.GuranteeMessageExistAsync(
            fireFlowableMessageContract.MessageType.ToString(),
            fireFlowableMessageContract.ProcessInstanceId,
            ct
        );
    }

    public Task UpdateVariableAsync(
        string processInstanceId,
        string name,
        object value,
        CancellationToken cancellationToken = default
    ) =>
        _flowable.UpdateProcessInstanceVariableAsync(
            processInstanceId,
            new FlowableVariableModel { Name = name, Value = value },
            cancellationToken
        );
}
