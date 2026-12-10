using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

public class ConsumptiveOwnerAndStaffModel : ExhibitionEventManagerModel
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
    public string? ConsumptiveActivity { get; set; }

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
}
