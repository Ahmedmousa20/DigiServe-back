using MediatR;

namespace services.Modules.services.VisaAttestation.Command.RestartWorkflow;

public sealed record RestartVisaAttestationWorkflowCommand(string RequestNumber) : IRequest;
