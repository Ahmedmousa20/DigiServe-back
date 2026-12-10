using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.New.Commands.RestartWorkflow;

public sealed record RestartConsumptiveWorkflowCommand(string RequestNumber) : IRequest;
