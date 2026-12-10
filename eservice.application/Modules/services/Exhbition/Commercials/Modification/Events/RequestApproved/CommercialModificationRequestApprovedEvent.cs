using core.Abstractions;
using MediatR;

namespace services.Modules.services.Exhbition.Commercials.Modification.Events.RequestApproved;

public sealed record CommercialModificationRequestApprovedEvent() : DomainEvent, INotification;
