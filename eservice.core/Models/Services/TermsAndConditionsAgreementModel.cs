namespace core.Models.Services;

public class TermsAndConditionsAgreementModel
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
    ///  مستندات روزنامة البوابة الإلكترونية المرفقة مع الطلب
    /// </summary>
    public List<ServicesCalenderDocModel>? CalenderDocs { get; set; }

    public bool CalenderDeclaration { get; set; }

    /// <summary>
    ///  أتعهد بأن المعلومات الواردة في هذا النموذج صحيحة
    /// </summary>
    public bool ConfirmInformationAccuracy { get; set; }

    /// <summary>
    ///  أتعهد بالالتزام بالضوابط والشروط
    /// </summary>
    public bool AgreeToTermsAndConditions { get; set; }

    public bool AgreeAllocateSpaceForFamiliesAndArtisans { get; set; } = false;

    public string? ApplicantNotesOnRequest { get; set; }

}
