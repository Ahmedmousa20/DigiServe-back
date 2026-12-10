namespace core.Models.Services.Summit.Steps;

public class SummitOwnerAndStaffModel
{
    public int? NumberOfPermanentJobs { get; set; }

    public int? NumberOfTemporaryJobs { get; set; }

    /// <summary>
    ///   هل مالك الفعاليه جهه حكوميه او جهه اخري
    /// </summary>
    public bool? IsEventOwnerGovernmentOrOther { get; set; }

    /// <summary>
    ///   هل داخل المملكه
    /// </summary>
    public bool? IsInsideKingdom { get; set; }

    /// <summary>
    /// رقم 700 الموحد
    /// </summary>
    public string? UnifiedNumber { get; set; }

    /// <summary>
    /// مرفق خطاب التفويض لاقامة فعالية
    /// </summary>
    public string? AuthorizationLetterAttachmentDocId { get; set; }

    /// <summary>
    /// اسم الجهة المالكة
    /// </summary>
    public string? OwningEntityName { get; set; }

    /// <summary>
    ///النشاط التجاري
    /// </summary>
    public string? CommercialActivity { get; set; }

    /// <summary>
    ///اسم المسؤول
    /// </summary>
    public string? AuthorizedPersonName { get; set; }

    /// <summary>
    ///البريد الإلكتروني
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    ///رقم الجوال
    /// </summary>
    public string? PhoneNumber { get; set; }
    public int? FKEventManagerId { get; set; }

    /// <summary>
    /// اسم الجهة المالكة
    /// </summary>
    public string? OwnerEntityName { get; set; }

    /// <summary>
    /// النشاط التجاري
    /// </summary>
    public string? BusinessActivity { get; set; }

    /// <summary>
    ///اسم المسؤول
    /// </summary>
    public string? ResponsiblePersonName { get; set; }

    /// <summary>
    /// رقم الجوال
    /// </summary>
    public string? MobileNumber { get; set; }
}
