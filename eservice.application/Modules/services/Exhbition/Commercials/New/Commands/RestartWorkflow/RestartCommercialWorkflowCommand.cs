using MediatR;

namespace services.Modules.services.Exhbition.Commercials.New.Commands.RestartWorkflow;

public sealed record RestartCommercialWorkflowCommand(string RequestNumber) : IRequest;
