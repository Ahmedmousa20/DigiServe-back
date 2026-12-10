using MediatR;

namespace services.Modules.services.Meetings.Internships.New.Commands.RestartWorkflow;

public sealed record RestartInternshipWorkflowCommand(string RequestNumber) : IRequest;
