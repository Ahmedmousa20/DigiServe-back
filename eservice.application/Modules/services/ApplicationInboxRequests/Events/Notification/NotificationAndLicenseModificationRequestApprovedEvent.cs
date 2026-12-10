using core.Abstractions;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Events.Notification;

public sealed record NotificationAndLicenseModificationRequestApprovedEvent() : DomainEvent, INotification;
