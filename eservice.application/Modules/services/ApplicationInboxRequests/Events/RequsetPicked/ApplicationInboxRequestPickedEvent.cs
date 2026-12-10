using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequsetPicked;

public sealed record ApplicationInboxRequestPickedEvent : DomainEvent, INotification;
