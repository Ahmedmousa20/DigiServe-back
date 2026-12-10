using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.RestartWorkflow;

public sealed record RestartAccompanyingConsumptiveWorkflowCommand(string RequestNumber) : IRequest;
