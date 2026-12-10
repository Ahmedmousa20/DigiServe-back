using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.services;
using Core.Entities;

namespace core.Entities.Services;

/// <summary>
/// سجل طلبات المستخدم لإضافة الفعالية إلى روزنامة البوابة الإلكترونية أو حذفها منها
/// The requesting user and the request date are <see cref="TransactionEntityBase.CreationUserId"/> and
/// <see cref="TransactionEntityBase.CreationDate"/>. At workflow approval, the user is taken from the saved
/// calendar submission. For direct calendar actions, the user is taken from the current request.
/// </summary>
[Table(nameof(ServicesCalenderLog), Schema = nameof(Services))]
public class ServicesCalenderLog : TransactionEntityBase
{
    public int FkRequestId { get; set; }

    [StringLength(50)]
    public string RequestNumber { get; set; }

    /// <summary>
    /// true: طلب إضافة إلى الروزنامة - false: طلب حذف من الروزنامة
    /// </summary>
    public bool IsAddedToCalender { get; set; }

    /// <summary>
    /// الإقرار بالموافقة على شروط رفع المحتوى (تبويب الإقرارات)
    /// </summary>
    public bool CalenderDeclaration { get; set; }

    [ForeignKey(nameof(FkRequestId))]
    public ApplicationInboxRequest ApplicationInboxRequest { get; set; }
}
