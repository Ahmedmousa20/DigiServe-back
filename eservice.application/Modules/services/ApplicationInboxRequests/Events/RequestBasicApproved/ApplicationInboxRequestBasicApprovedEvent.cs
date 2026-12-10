using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestBasicApproved;

public sealed record ApplicationInboxRequestBasicApprovedEvent : DomainEvent, INotification;
