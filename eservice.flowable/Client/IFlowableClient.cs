using integration.Models;

namespace integration.Client;

public interface IFlowableClient
{
    Task<string> StartProcessAsync(
        StartProcessInstancePayloadModel payloadModel,
        CancellationToken cancellationToken = default
    );
    Task CompleteTaskAsync(
        string taskId,
        string userId,
        CompleteTaskPayloadModel payloadModel,
        CancellationToken cancellationToken = default
    );
    Task SendMessageAsync(string messageName, string processInstanceId, CancellationToken cancellationToken = default);
    Task AssignTaskByIdAsync(string taskId, string userId, CancellationToken cancellationToken = default);

    Task AssignTaskByInstanceIdAsync(
        string processInstanceId,
        string userId,
        CancellationToken cancellationToken = default
    );
    Task<FlowableTaskModel> GetTaskByIdAsync(string taskId, CancellationToken cancellationToken = default);

    Task<FlowableTaskModel> GetTaskByProcessInstanceIdAsync(
        string processInstanceId,
        CancellationToken cancellationToken = default
    );

    Task<List<FlowableTaskModel>> GetTasksByProcessInstanceIdAsync(
        string processInstanceId,
        CancellationToken cancellationToken = default
    );
    Task<FlowableVariableModel> GetProcessVariableByProcessInstance(
        string processInstanceId,
        string variableName,
        CancellationToken cancellationToken = default
    );
    Task<bool> GuranteeMessageExistAsync(
        string messageName,
        string processInstanceId,
        CancellationToken cancellationToken
    );

    Task UpdateProcessInstanceVariableAsync(
        string processInstanceId,
        FlowableVariableModel model,
        CancellationToken cancellationToken = default
    );
}
