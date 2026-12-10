using core.Entities.services;

namespace services.Modules.Portal.Events;

public interface IPortalEventService
{
    /// <summary>
    /// نشر الفعالية على بوابة سيجا الإلكترونية بعد إصدار الرخصة
    /// Pushes the approved request to the portal as an e-service event. Does nothing when the
    /// request has no <c>ServicesCalender</c> rows.
    /// </summary>
    Task PublishNewApprovedRequestAsync(ApplicationInboxRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// إعادة نشر الفعالية على بوابة سيجا الإلكترونية بعد اعتماد طلب التعديل
    /// Pushes the main request to the portal again once an approved modification has been merged into it, so
    /// the portal is told this is an update to an event it already knows. Does nothing when the request has no
    /// <c>ServicesCalender</c> rows.
    /// </summary>
    Task PublishModificationApprovedRequestAsync(
        ApplicationInboxRequest request,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// حذف الفعالية من بوابة سيجا الإلكترونية
    /// Asks the portal to drop the event. Does nothing when the request number is unknown to us or carries
    /// no application number, since that is the identifier the portal knows the event by.
    /// </summary>
    Task RemoveRequestAsync(string requestNumber, CancellationToken cancellationToken = default);
}
