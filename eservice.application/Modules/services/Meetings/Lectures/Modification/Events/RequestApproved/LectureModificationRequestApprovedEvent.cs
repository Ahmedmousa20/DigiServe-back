using core.Abstractions;
using MediatR;

namespace services.Modules.services.Meetings.Lectures.Modification.Events.RequestApproved;

public sealed record LectureModificationRequestApprovedEvent() : DomainEvent, INotification;
