using MediatR;

namespace services.Modules.services.Meetings.Lectures.New.Commands.RestartWorkflow;

public sealed record RestartLectureWorkflowCommand(string RequestNumber) : IRequest;
