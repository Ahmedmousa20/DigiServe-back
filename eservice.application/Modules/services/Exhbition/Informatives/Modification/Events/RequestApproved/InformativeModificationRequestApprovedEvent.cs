using core.Abstractions;
using MediatR;

namespace services.Modules.services.Exhbition.Informatives.Modification.Events.RequestApproved;

public sealed record InformativeModificationRequestApprovedEvent() : DomainEvent, INotification;
