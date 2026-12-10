using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestApproved;

public sealed record ApplicationInboxRequestApprovedEvent() : DomainEvent, INotification;
