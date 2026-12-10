using MediatR;

namespace services.Modules.services.Meetings.Gatherings.New.Commands.ReStartWorkflow;

public sealed record RestartGatheringWorkflowCommand(string RequestNumber) : IRequest;
