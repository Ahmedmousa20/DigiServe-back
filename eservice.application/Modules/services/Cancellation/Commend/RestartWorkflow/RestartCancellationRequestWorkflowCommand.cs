using MediatR;

namespace services.Modules.services.Cancellation.Commend.RestartWorkflow;

public sealed record RestartCancellationRequestWorkflowCommand(string RequestNumber) : IRequest;
