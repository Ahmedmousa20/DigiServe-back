using System.ComponentModel.DataAnnotations;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using core.Models.Admin.Lookup;

namespace core.Models.Services.Meetings.Modification.ReadModels;

public class MeetingModificationDetailsReadModel
{
    public int Id { get; set; }

    public string RequestNumber { get; set; }

    /// <summary>
    ///  المنطقة
    /// </summary>
    public int? FKRegionId { get; set; }

    /// <summary>
    ///  المدينة
    /// </summary>
    public int? FKCityId { get; set; }

    /// <summary>
    ///  تصنيف الموقع
    /// </summary>
    public int? FKLocationCategoryId { get; set; }

    /// <summary>
    /// الموقع
    /// </summary>
    public int? FKLocationId { get; set; }
    public int? FKServiceId { get; set; }

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public double? NumberRegions { get; set; }

    /// <summary>
    /// مقدار المساحة المستأجرة
    /// </summary>
    public double? AmountOfRentedArea { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string? IssueDateHijri { get; set; }

    /// <summary>
    ///  الموعد من
    /// </summary>
    public TimeOnly? IssueAppointment { get; set; }

    /// <summary>
    ///  الموعد الي
    /// </summary>
    public TimeOnly? DueAppointment { get; set; }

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
    ///   سبب التعديل
    /// </summary>
    [StringLength(4000)]
    public string EditReason { get; set; }

    public bool IsDateChanged { get; set; } = false;

    public bool IsPlaceChanged { get; set; } = false;

    public bool ConditionsAndTermsApproval { get; init; }
    public bool FinancialFeesApproval { get; init; }
    public bool InformationCorrectApproval { get; init; }
    public int InternationalAttendeesNumber { get; set; }
    public int LocalAttendeesNumber { get; set; }
    public SubLookupModel City { get; set; }
    public ReadCapabilitiesHeadquarterModel Location { get; set; }
}
