using System.Net;
using System.Net.Http.Json;
using integration.Helpers;
using integration.Models;
using static core.Enum.Enum;

namespace integration.Client;

public sealed class FlowableClient : IFlowableClient
{
    private readonly HttpClient _client;

    public FlowableClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<string> StartProcessAsync(
        StartProcessInstancePayloadModel payloadModel,
        CancellationToken ct = default
    )
    {
        var response = await _client.PostAsJsonAsync("runtime/process-instances", payloadModel, ct);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<ProcessInstanceResponseModel>(cancellationToken: ct);
        return data!.Id;
    }

    public async Task CompleteTaskAsync(
        string taskId,
        string userId,
        CompleteTaskPayloadModel payloadModel,
        CancellationToken ct = default
    )
    {
        var task = await GetTaskByIdAsync(taskId, ct);
        var decision = payloadModel
            .Variables.Find(x => x.Name == FlowableConstants.Variables.Decision)
            ?.Value.ToString();
        if (decision != Decision.Pick.ToString() && task.Assignee == null)
            throw new Exception("Task must be assigned before taking action.");

        if (decision != Decision.Pick.ToString() && task.Assignee != userId)
            throw new Exception("Only the assignee may take actions.");

        var response = await _client.PostAsJsonAsync($"runtime/tasks/{taskId}", payloadModel, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task SendMessageAsync(string messageName, string processInstanceId, CancellationToken ct = default)
    {
        var query =
            $"runtime/executions?processInstanceId={WebUtility.UrlEncode(processInstanceId)}"
            + $"&messageEventSubscriptionName={WebUtility.UrlEncode(messageName)}";

        var executionResponse = await _client.GetFromJsonAsync<ExecutionQueryResponse<ExecutionModel>>(query, ct);

        var execution = executionResponse?.Data?.FirstOrDefault();
        if (execution == null)
            throw new Exception($"No execution found for message '{messageName}' in process '{processInstanceId}'");

        var body = new
        {
            action = "messageEventReceived",
            messageName,
            variables = Array.Empty<object>(),
        };

        var result = await _client.PutAsJsonAsync($"runtime/executions/{execution.Id}", body, ct);
        result.EnsureSuccessStatusCode();
    }

    public async Task<bool> GuranteeMessageExistAsync(
        string messageName,
        string processInstanceId,
        CancellationToken cancellationToken
    )
    {
        var query =
            $"runtime/executions?processInstanceId={WebUtility.UrlEncode(processInstanceId)}"
            + $"&messageEventSubscriptionName={WebUtility.UrlEncode(messageName)}";

        var executionResponse = await _client.GetFromJsonAsync<ExecutionQueryResponse<ExecutionModel>>(
            query,
            cancellationToken
        );
        var execution = executionResponse?.Data?.FirstOrDefault();

        return execution != null;
    }

    public async Task AssignTaskByIdAsync(string taskId, string userId, CancellationToken cancellationToken = default)
    {
        var payload = new { assignee = userId };
        await _client.PutAsJsonAsync($"runtime/tasks/{taskId}", payload, cancellationToken);
    }

    public async Task AssignTaskByInstanceIdAsync(
        string processInstanceId,
        string userId,
        CancellationToken cancellationToken = default
    )
    {
        var task = await GetTaskByProcessInstanceIdAsync(processInstanceId, cancellationToken);
        var payload = new { assignee = userId };
        await _client.PutAsJsonAsync($"runtime/tasks/{task.Id}", payload, cancellationToken);
    }

    public async Task<FlowableTaskModel> GetTaskByIdAsync(string taskId, CancellationToken cancellationToken = default)
    {
        return await _client.GetFromJsonAsync<FlowableTaskModel>($"runtime/tasks/{taskId}");
    }

    public async Task<FlowableTaskModel> GetTaskByProcessInstanceIdAsync(
        string processInstanceId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _client.GetFromJsonAsync<ExecutionQueryResponse<FlowableTaskModel>>(
            $"runtime/tasks?processInstanceId={processInstanceId}"
        );
        return result.Data.FirstOrDefault();
    }

    public async Task<List<FlowableTaskModel>> GetTasksByProcessInstanceIdAsync(
        string processInstanceId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _client.GetFromJsonAsync<ExecutionQueryResponse<FlowableTaskModel>>(
            $"runtime/tasks?processInstanceId={processInstanceId}"
        );
        return result.Data;
    }

    public async Task<FlowableVariableModel> GetProcessVariableByProcessInstance(
        string processInstanceId,
        string variableName,
        CancellationToken cancellationToken = default
    )
    {
        return await _client.GetFromJsonAsync<FlowableVariableModel>(
            $"runtime/process-instances/{processInstanceId}/variables/{variableName}"
        );
    }

    public async Task UpdateProcessInstanceVariableAsync(
        string processInstanceId,
        FlowableVariableModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _client.PutAsJsonAsync(
            $"runtime/process-instances/{processInstanceId}/variables/{model.Name}",
            new { name = model.Name, value = model.Value },
            cancellationToken
        );
    }
}
