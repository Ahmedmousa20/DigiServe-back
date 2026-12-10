using core.Entities.Notification;
using core.Entities.services;
using static core.Enum.Enum;

namespace services.Notifications;

public interface INotificationService
{
    Task SendToAllInternalUsers(ApplicationInboxRequest request);
    Task SendToInternalUser(ApplicationInboxRequest request, int profileId);
    Task SendToLicenseEmployees(ApplicationInboxRequest request);
    Task SendToLicenseManagers(ApplicationInboxRequest request);
    Task SendToLicenseGeneralManagers(ApplicationInboxRequest request);
    Task SendToApplicant(ApplicationInboxRequest request, NotificationTemplateType? templateType = null, string? rejectionReasons = null);
    Task MarkAllAsReadForProfileAsync(int userProfileId);
    Task<int> GetUnreadCountByProfileIdAsync(int userProfileId);
    Task MarkAllAsReadForLinkedAccountAsync(int linkedAccountId);
    Task<int> GetUnreadCountByLinkedAccountIdAsync(int linkedAccountId);
    Task<IEnumerable<NotificationAudit>> getLastThreeNotificationsForProfile(int profileId);
    Task<IEnumerable<NotificationAudit>> getLastThreeNotificationsForLinkedAccount(int linkedAccountId);


}
