using core.Abstractions;
using MediatR;

namespace services.Modules.services.Summits.Seminars.Modification.Events.RequestApproved;

public sealed record SeminarModificationRequestApprovedEvent() : DomainEvent, INotification;
