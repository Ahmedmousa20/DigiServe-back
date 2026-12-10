using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Commands.RestartWorkflow;

public sealed record RestartApplicationInboxRequestWorkflowCommand(string RequestNumber) : IRequest;
