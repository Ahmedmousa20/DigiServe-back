using MediatR;

namespace services.Modules.services.Summits.AccompanyingCommercials.New.Commands.RestartWorkflow;

public sealed record RestartAccompanyingCommercialWorkflowCommand(string RequestNumber) : IRequest;
