using MediatR;

namespace services.Modules.services.Summits.Conferences.New.Commands.RestartWorkflow;

public sealed record RestartConferenceWorkflowCommand(string RequestNumber) : IRequest;
