using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestReturnedToApplicant;

public sealed record ApplicationInboxRequestReturnedToApplicantEvent : DomainEvent, INotification;
