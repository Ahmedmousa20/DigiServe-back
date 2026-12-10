using core.Abstractions;
using MediatR;

namespace services.Modules.services.Meetings.Gatherings.Modification.Events.RequestApproved;

public sealed record GatheringModificationRequestApprovedEvent() : DomainEvent, INotification;
