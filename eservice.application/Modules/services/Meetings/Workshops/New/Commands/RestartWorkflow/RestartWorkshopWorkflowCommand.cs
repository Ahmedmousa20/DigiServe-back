using MediatR;

namespace services.Modules.services.Meetings.Workshops.New.Commands.RestartWorkflow;

public sealed record RestartWorkshopWorkflowCommand(string RequestNumber) : IRequest;
