using MediatR;

namespace services.Modules.services.Summits.Seminars.New.Commands.RestartWorkflow;

public sealed record RestartSeminarWorkflowCommand(string RequestNumber) : IRequest;
