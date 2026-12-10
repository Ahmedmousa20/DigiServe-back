using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestReturnedForCivilDefenseReAttached;

public sealed record ApplicationInboxRequestReturnedForReAttachCivilDefenseEvent : DomainEvent, INotification;
