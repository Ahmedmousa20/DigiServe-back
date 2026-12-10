using System.ComponentModel.DataAnnotations;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Admin.Lookup;

namespace core.Models.Services.Meetings.New.ReadModels;

public class MeetingRequestDetailsReadModel : IModelMarker
{
    public int Id { get; set; }

    public string RequestNumber { get; set; }

    public long LicenceNumber { get; set; }

    public int FKLinkedAccountId { get; set; }

    /// <summary>
    /// الخدمة المطلوبة
    /// </summary>
    public int FKServiceId { get; set; }

    /// <summary>
    /// القسم
    /// </summary>
    public int FKEconomicSectionId { get; set; }

    /// <summary>
    ///  المجموعة
    /// </summary>
    public int FKGroupId { get; set; }

    /// <summary>
    /// الفئة
    /// </summary>
    public int FKCategoryId { get; set; }

    /// <summary>
    /// الجهة المشاركة
    /// </summary>
    public int? FKActiveParticipantId { get; set; }

    /// <summary>
    ///  نوع الحضور
    /// </summary>
    public int FKParticipantTypeId { get; set; }

    /// <summary>
    /// اسم جهة العمل
    /// </summary>
    public string? ActiveParticipantName { get; set; }

    /// <summary>
    ///  وصف الموضوع
    /// </summary>
    [StringLength(4000)]
    public string Description { get; set; }

    /// <summary>
    /// عدد الحضور المحليين
    /// </summary>
    public int LocalAttendeesNumber { get; set; }

    /// <summary>
    /// عدد الحضور الدوليين
    /// </summary>
    public int InternationalAttendeesNumber { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string IssueDateHijri { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    [StringLength(250)]
    public string NameEn { get; set; }

    /// <summary>
    ///الاسم باللغة العربية
    /// </summary>
    [StringLength(250)]
    public string NameAr { get; set; }

    /// <summary>
    /// الاسم المختصر
    /// </summary>
    [StringLength(250)]
    public string ShortName { get; set; }

    /// <summary>
    ///  الموعد من
    /// </summary>
    public TimeOnly IssueAppointment { get; set; }

    /// <summary>
    ///  الموعد الي
    /// </summary>
    public TimeOnly DueAppointment { get; set; }

    /// <summary>
    /// هل مالك الفعالية جهة حكومية
    /// </summary>
    public bool IsGovernmentAgency { get; set; }

    /// <summary>
    /// تحديد الجهة
    /// </summary>
    public bool? InsideTheKingdom { get; set; }

    /// <summary>
    /// اسم الجهة المالكة
    /// </summary>
    public string? OwnerName { get; set; }

    /// <summary>
    /// النشاط التجاري
    /// </summary>
    public string? CommercialActivityName { get; set; }

    /// <summary>
    /// اسم المسؤول
    /// </summary>
    public string? OfficialAssigneeName { get; set; }

    /// <summary>
    /// البريد الالكتروني
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// رقم هاتف المسؤول
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// رقم 700 الموحد
    /// </summary>
    [StringLength(250)]
    public string? UnifiedNumber { get; set; }

    /// <summary>
    /// مرفق خطاب التفويض لإقامة الفعالية
    /// </summary>
    [StringLength(250)]
    public string? AttachmentUrl { get; set; }

    /// <summary>
    ///  مدير الفعالية
    /// </summary>
    public int FKEventManagerId { get; set; }

    /// <summary>
    ///  المنطقة
    /// </summary>
    public int FKRegionId { get; set; }

    /// <summary>
    ///  المدينة
    /// </summary>
    public int FKCityId { get; set; }

    /// <summary>
    ///  تصنيف الموقع
    /// </summary>
    public int FKLocationCategoryId { get; set; }

    /// <summary>
    /// الموقع
    /// </summary>
    public int FKLocationId { get; set; }

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public double NumberRegions { get; set; }

    /// <summary>
    /// مقدار المساحة المستأجرة
    /// </summary>
    public double AmountOfRentedArea { get; set; }

    /// <summary>
    /// الاقرار بأن جميع الرسوم المالية غير مستردة بعد اعتماد الترخيص
    /// </summary>
    public bool FinancialFeesApproval { get; set; }

    /// <summary>
    /// اتعهد بان المعلومات الواردة في هذا النموزج صحيحة
    /// </summary>
    public bool InformationCorrectApproval { get; set; }

    /// <summary>
    /// اتعهد بالالتزام بالضوابط والشروط
    /// </summary>
    public bool ConditionsAndTermsApproval { get; set; }

    /// <summary>
    /// الموافقة على الاستفادة من البوابة الالكترونية في تقديم الخدمات
    /// </summary>
    public bool ElectronicPortalApproval { get; set; }

    public bool IsActive { get; set; }

    public ReadCapabilitiesHeadquarterModel Location { get; set; }

    public SubLookupModel City { get; set; }
    public LookupModel Region { get; set; }
}
