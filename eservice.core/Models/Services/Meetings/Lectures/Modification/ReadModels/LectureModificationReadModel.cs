using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.Entities.services;
using core.Models.Admin.Lookup;
using core.Models.Payments;

namespace core.Models.Services.Meetings.Lectures.Modification.ReadModels;

public class LectureModificationReadModel : TransactionEntityBase, IModelMarker
{
    public string RequestNumber { get; set; }

    public string ApplicationNumber { get; set; }
    public DateTime? LectureDate { get; set; }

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

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public double? NumberRegions { get; set; }

    /// <summary>
    /// مقدار المساحة المستأجرة
    /// </summary>
    public double? AmountOfRentedArea { get; set; }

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
    public string EditResone { get; set; }

    /// <summary>
    ///  الموعد من
    /// </summary>
    public TimeOnly? IssueAppointment { get; set; }

    /// <summary>
    ///  الموعد الي
    /// </summary>
    public TimeOnly? DueAppointment { get; set; }

    public DateTime ModCreationDate { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime? IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime? DueDateGregorian { get; set; }

    public string IssueDateHijri { get; set; }

    public string DueDateHijri { get; set; }

    public bool IsActive { get; set; }

    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }

    [ForeignKey(nameof(FKCityId))]
    public SubLookupModel City { get; set; }

    [ForeignKey(nameof(FKRegionId))]
    public LookupModel Region { get; set; }

    [ForeignKey(nameof(FKLocationCategoryId))]
    public LookupModel LocationCategory { get; set; }

    [ForeignKey(nameof(FKLocationId))]
    public CapabilitiesHeadquarter Location { get; set; }

    // =====================
    // Extra read/summary fields (NOT persisted)
    // =====================

    [NotMapped]
    public string? EmployeeNameAr { get; set; }

    [NotMapped]
    public string? EmployeeName { get; set; }

    [NotMapped]
    public string? ModificationStatusNameAr { get; set; }

    [NotMapped]
    public string? ModificationStatusName { get; set; }

    [NotMapped]
    public int? FkStatusId { get; set; }

    /// <summary>
    /// Original Lecture status (from inboxLecture)
    /// </summary>
    [NotMapped]
    public string? LectureStatusNameAr { get; set; }

    [NotMapped]
    public string? LectureStatusName { get; set; }

    [NotMapped]
    public string? ModServiceNameAr { get; set; }

    [NotMapped]
    public string? ModServiceName { get; set; }

    /// <summary>
    /// City/Location names for ORIGINAL Lecture (not modification)
    /// </summary>
    [NotMapped]
    public string? LectureCityNameAr { get; set; }

    [NotMapped]
    public string? LectureCityName { get; set; }

    [NotMapped]
    public string? LectureLocationNameAr { get; set; }

    [NotMapped]
    public string? LectureLocationName { get; set; }

    [NotMapped]
    public string? LectureRegionAr { get; set; }

    [NotMapped]
    public string? LectureRegion { get; set; }

    /// <summary>
    /// Human-readable names for modification city/location/region (if you need text not only FK)
    /// </summary>
    [NotMapped]
    public string? ModCityNameAr { get; set; }

    [NotMapped]
    public string? ModCityName { get; set; }

    /// <summary>معرف المقر - يُستخدم لفتح تفاصيل الموقع</summary>
    [NotMapped]
    public int? LocationId { get; set; }

    [NotMapped]
    public string? ModLocationNameAr { get; set; }

    [NotMapped]
    public string? ModLocationName { get; set; }

    [NotMapped]
    public string? ModRegionAr { get; set; }

    [NotMapped]
    public string? ModRegion { get; set; }

    /// <summary>
    /// Duration computed from Gregorian dates
    /// </summary>
    [NotMapped]
    public int? DurationDays { get; set; }

    /// <summary>
    /// Attachments
    /// </summary>
    [NotMapped]
    public string? GeneralEventPlanDocId { get; set; }

    [NotMapped]
    public string? BookingAttachmentDocId { get; set; }

    /// <summary>
    /// Halls/Areas (computed)
    /// </summary>
    [NotMapped]
    public int NumberHalls { get; set; }

    [NotMapped]
    public double TotalArea { get; set; }

    public string? EditReason { get; set; }

    /// <summary>
    /// If you want to expose a "final" rented area (mod if exists else Lecture) as a read field
    /// NOTE: your entity already has AmountOfRentedArea as double; this one is optional.
    /// </summary>
    [NotMapped]
    public double? EffectiveRentedArea { get; set; }

    [NotMapped]
    public List<LectureHallSummaryReadModel> Halls { get; set; } = new();

    /// <summary>
    /// If you still want to return the inbox entity object itself (optional)
    /// Replace ApplicationInboxRequest with your actual type.
    /// </summary>
    [NotMapped]
    public ApplicationInboxRequest? ApplicationInbox { get; set; }

    /// <summary>
    /// Latest invoice for this modification request (optional)
    /// </summary>
    [NotMapped]
    public List<InvoiceModel> Invoice { get; set; } = new();
    public bool? ConditionsAndTermsApproval { get; init; }
    public bool? FinancialFeesApproval { get; init; }
    public bool? InformationCorrectApproval { get; init; }
}
