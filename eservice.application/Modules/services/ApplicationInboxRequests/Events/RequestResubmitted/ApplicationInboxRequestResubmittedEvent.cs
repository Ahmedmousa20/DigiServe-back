using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestResubmitted;

public sealed record ApplicationInboxRequestResubmittedEvent : DomainEvent, INotification;
