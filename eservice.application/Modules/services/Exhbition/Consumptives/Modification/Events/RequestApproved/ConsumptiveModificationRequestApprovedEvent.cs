using core.Abstractions;
using MediatR;

namespace services.Modules.services.Exhbition.Consumptives.Modification.Events.RequestApproved;

public sealed record ConsumptiveModificationRequestApprovedEvent() : DomainEvent, INotification;
