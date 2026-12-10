using MediatR;

namespace services.Modules.services.Exhbition.Informatives.New.Commands.RestartWorkflow;

public sealed record RestartInformativeWorkflowCommand(string RequestNumber) : IRequest;
