using core.Entities.services;
using core.Models.Services;

namespace services.Modules.services.ServicesCalenders.Shared;

/// <summary>
/// مستندات روزنامة البوابة الإلكترونية الخاصة بطلبات تعديل المعارض والقمم
/// </summary>
public interface IServicesCalenderModificationService
{
    /// <summary>
    /// حفظ مستندات الروزنامة المرفقة مع طلب التعديل بدلاً من المسجلة عليه سابقاً
    /// </summary>
    Task SaveModificationDocsAsync(
        ApplicationInboxRequest modificationInbox,
        bool? addedToElectronicPortalCalendar,
        List<ServicesCalenderDocModel>? docs,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// عند اعتماد طلب التعديل تحل مستندات روزنامته محل مستندات الطلب الأساسي ثم يعاد نشر الفعالية على البوابة
    /// أما إذا لم يرفق طلب التعديل أي مستندات روزنامة فيحتفظ الطلب الأساسي بمستنداته ويعاد نشر الفعالية كطلب تعديل معتمد
    /// </summary>
    Task MergeIntoMainRequestAsync(
        string modificationRequestNumber,
        ApplicationInboxRequest mainInbox,
        CancellationToken cancellationToken
    );
}
