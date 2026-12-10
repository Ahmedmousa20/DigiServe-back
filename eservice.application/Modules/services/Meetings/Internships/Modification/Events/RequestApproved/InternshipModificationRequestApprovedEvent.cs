using core.Abstractions;
using MediatR;

namespace services.Modules.services.Meetings.Workshops.Modification.Events.RequestApproved;

public sealed record InternshipModificationRequestApprovedEvent() : DomainEvent, INotification;
