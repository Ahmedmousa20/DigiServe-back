using core.Entities.Notification;
using Microsoft.AspNetCore.SignalR;
using services.Notifications;

namespace services.Hubs.Notifications;

public class NotificationHub(INotificationService notificationService) : Hub<INotificationHub>
{
    #region internal
    public async Task<int> GetUnreadCountByProfile(int profileId)
    {
        var result = await notificationService.GetUnreadCountByProfileIdAsync(profileId);
        return result;
    }

    public async Task MarkAllAsReadForProfile(int profileId)
    {
        await notificationService.MarkAllAsReadForProfileAsync(profileId);
    }

    public async Task<IEnumerable<NotificationAudit>> GetLastThreeForProfile(int profileId)
    {
        var result = await notificationService.getLastThreeNotificationsForProfile(profileId);
        return result ?? Enumerable.Empty<NotificationAudit>();
    }
    #endregion

    #region external
    public async Task<int> GetUnreadCountByLinkedAccount(int linkedAccountId)
    {
        var result = await notificationService.GetUnreadCountByLinkedAccountIdAsync(linkedAccountId);
        return result;
    }

    public async Task MarkAllAsReadForLinkedAccount(int linkedAccountId)
    {
        await notificationService.MarkAllAsReadForLinkedAccountAsync(linkedAccountId);
    }

    public async Task<IEnumerable<NotificationAudit>> GetLastThreeForLinkedAccount(int linkedAccountId)
    {
        var result = await notificationService.getLastThreeNotificationsForLinkedAccount(linkedAccountId);
        return result ?? Enumerable.Empty<NotificationAudit>();
    }
    #endregion
    // Add caller to a group
    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    // Remove caller from a group
    public async Task LeaveGroup(string groupName) =>
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
}
