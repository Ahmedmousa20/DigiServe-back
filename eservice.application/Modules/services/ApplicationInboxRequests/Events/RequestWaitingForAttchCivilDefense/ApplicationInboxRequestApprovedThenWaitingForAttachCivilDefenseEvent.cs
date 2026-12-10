using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestWaitingForAttchCivilDefense;

public sealed record ApplicationInboxRequestApprovedThenWaitingForAttachCivilDefenseEvent : DomainEvent, INotification;
