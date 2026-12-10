using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestCivilDefenseAttached;

public sealed record ApplicationInboxRequestCivilDefenseAttachedEvent : DomainEvent, INotification;
