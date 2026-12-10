using core.Entities.Notification;

namespace services.Hubs.Notifications;

public interface INotificationHub
{
    Task ReceiveMessage(NotificationAudit audit);
}
