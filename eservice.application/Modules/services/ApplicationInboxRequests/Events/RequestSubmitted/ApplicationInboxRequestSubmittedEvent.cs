using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestSubmitted;

public sealed record ApplicationInboxRequestSubmittedEvent : DomainEvent, INotification;
