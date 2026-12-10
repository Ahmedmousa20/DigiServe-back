using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestReturnedForModification;

public sealed record ApplicationInboxRequestReturnedForModificationEvent() : DomainEvent, INotification;
