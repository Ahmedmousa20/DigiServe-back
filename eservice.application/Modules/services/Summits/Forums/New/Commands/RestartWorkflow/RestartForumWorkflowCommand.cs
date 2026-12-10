using MediatR;

namespace services.Modules.services.Summits.Forums.New.Commands.RestartWorkflow;

public sealed record RestartForumWorkflowCommand(string RequestNumber) : IRequest;
