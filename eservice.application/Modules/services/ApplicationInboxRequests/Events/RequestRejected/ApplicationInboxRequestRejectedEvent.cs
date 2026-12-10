using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestRejected;

public sealed record ApplicationInboxRequestRejectedEvent : DomainEvent, INotification;
