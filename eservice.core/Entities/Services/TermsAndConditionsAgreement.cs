using Core.Entities;

namespace core.Entities.Services;

public class TermsAndConditionsAgreement : TransactionEntityBase
{
    /// <summary>
    ///  أقر بأن جميع الرسوم المالية غير مستردة بعد اعتماد الترخيص
    /// </summary>
    public bool IsFeesNonRefundableAfterApproval { get; set; }

    /// <summary>
    ///  إضافة إلى روزنامة البوابة الإلكترونية
    /// </summary>
    public bool? AddedToElectronicPortalCalendar { get; set; }

    /// <summary>
    ///  أتعهد بأن المعلومات الواردة في هذا النموذج صحيحة
    /// </summary>
    public bool ConfirmInformationAccuracy { get; set; }

    /// <summary>
    ///  أتعهد بالالتزام بالضوابط والشروط
    /// </summary>
    public bool AgreeToTermsAndConditions { get; set; }
}
