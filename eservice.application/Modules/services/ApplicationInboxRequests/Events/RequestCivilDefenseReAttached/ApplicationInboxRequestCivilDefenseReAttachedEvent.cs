using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestCivilDefenseReAttached;

public sealed record ApplicationInboxRequestCivilDefenseReAttachedEvent : DomainEvent, INotification;
