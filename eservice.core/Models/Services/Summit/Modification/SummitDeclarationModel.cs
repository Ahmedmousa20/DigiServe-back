using core.Models.Services;

namespace core.Models.services.Summit.Modification;

public class SummitDeclarationModel
{
    public bool? IsFeesNonRefundable { get; set; }
    public bool? IsCorrectInfo { get; set; }
    public bool? IsTermsAndConditions { get; set; }

    /// <summary>
    ///  إضافة إلى روزنامة البوابة الإلكترونية
    /// </summary>
    public bool? AddedToElectronicPortalCalendar { get; set; }

    /// <summary>
    ///  مستندات روزنامة البوابة الإلكترونية المرفقة مع طلب التعديل
    /// </summary>
    public List<ServicesCalenderDocModel>? CalenderDocs { get; set; }

    public bool CalenderDeclaration { get; set; }
}
