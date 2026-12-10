using core.Abstractions;
using MediatR;

namespace services.Modules.services.Summits.AccompanyingConsumptives.Modification.Events.RequestApproved;

public sealed record AccompanyingConsumptiveModificationRequestApprovedEvent() : DomainEvent, INotification;
