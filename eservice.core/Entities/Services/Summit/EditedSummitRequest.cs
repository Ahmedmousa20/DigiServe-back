using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Admin.Setting;
using core.Entities.Lookup;
using core.Entities.Master;

namespace core.Entities.Services.Summit;

public class EditedSummitRequest : TransactionEntityBase
{
    #region main props
    public string RequestNumber { get; set; }

    /// <summary>
    ///  الاسم باللغة الانجليزية
    /// </summary>
    [StringLength(250)]
    public string? NameEn { get; set; }

    /// <summary>
    ///الاسم باللغة العربية
    /// </summary>
    [StringLength(250)]
    public string? NameAr { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }

    /// <summary>
    ///  تصنيف الموقع
    /// </summary>
    public int? FKLocationCategoryId { get; set; }

    /// <summary>
    ///  المنطقة
    /// </summary>
    public int? FKRegionId { get; set; }

    /// <summary>
    ///  المدينة
    /// </summary>
    public int? FKCityId { get; set; }

    /// <summary>
    /// اسم الموقع
    /// </summary>
    public int? FKLocationId { get; set; }

    /// <summary>
    /// عدد المناطق المخصصة للعرض
    /// </summary>
    public int NumberRegions { get; set; }

    /// <summary>
    /// الخدمة المطلوبة
    /// </summary>
    public int FKServiceId { get; set; }

    /// <summary>
    ///   لمعرفه هل تصنيف الموقع تابع للدائم او للمؤقت
    /// </summary>
    public string ShortName { get; set; }

    /// <summary>
    /// The reason for requesting the modification to the AccompanyingCommercial Summit.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public string? EditReason { get; set; }

    /// <summary>
    /// Additional notes or comments related to the modification request.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Indicates whether the applicant acknowledges that the fees are non-refundable.
    /// (Captured in the second step of the workflow.)
    /// </summary>
    public bool? IsFeesNonRefundable { get; set; }

    /// <summary>
    /// Indicates whether the applicant confirms that all provided information is correct.
    /// (Captured in the second step of the workflow.)
    /// </summary>
    public bool? IsCorrectInfo { get; set; }

    /// <summary>
    /// Indicates whether the applicant agrees to the terms and conditions.
    /// (Captured in the second step of the workflow.)
    /// </summary>
    public bool? IsTermsAndConditions { get; set; }

    /// <summary>
    /// The starting time of the AccompanyingCommercial Summit event.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public TimeOnly TimeFrom { get; set; }

    /// <summary>
    /// The ending time of the AccompanyingCommercial Summit event.
    /// (Captured in the third step of the workflow.)
    /// </summary>
    public TimeOnly TimeTo { get; set; }

    /// <summary>
    /// The neighborhood where the event venue is located.
    /// </summary>
    public string? Neighborhood { get; set; }

    /// <summary>
    /// The street address of the event venue.
    /// </summary>
    public string? Street { get; set; }

    //public string? ServiceNameAr { get; set; } = default!;
    //public string? ServiceNameEn { get; set; } = default!;

    /// <summary>
    /// A detailed description of the event venue location.
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    /// A map or navigation link (e.g., Google Maps URL) for the event venue location.
    /// </summary>
    public string? LocationLink { get; set; }

    /// <summary>
    /// The total area of the event venue space.
    /// </summary>
    public decimal? EventVenueSpace { get; set; }

    /// <summary>
    /// The amount of space rented within the event venue.
    /// </summary>
    public decimal? AmountOfRentedSpace { get; set; }

    /// <summary>
    /// The number of display areas (booths, stands, etc.) available in the event venue.
    /// </summary>
    public int? NumberOfDisplayAreas { get; set; }

    /// <summary>
    ///  المخطط الهندسي للفعالية
    /// </summary>
    public string? EventLayoutDocId { get; set; }

    /// <summary>
    ///  مرفق عدم ممناعة البلديه / ترخيص بلدى
    /// </summary>
    public string? MunicipalLicenseDocId { get; set; }

    /// <summary>
    /// خطة العمل
    /// </summary>
    public string? WorkplanDocId { get; set; }

    /// <summary>
    /// حجز موقع الفعالية
    /// </summary>
    public string? BokkEventLocationDocId { get; set; }

    /// <summary>
    /// اثبات وكالة /ملكية المنتج
    /// </summary>
    public string? ProductOwnershipDocId { get; set; }

    /// <summary>
    /// المخطط العام للفعالية
    /// </summary>
    public string? GeneralEventPlanDocId { get; set; }
    public bool IsDateChanged { get; set; } = false;
    public bool IsPlaceChanged { get; set; } = false;

    public bool IsLocationCategoryPermenant { get; set; }
    public int FKLinkedAccountId { get; set; }


    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }


    #endregion

    #region one relations

    [ForeignKey(nameof(FKLocationCategoryId))]
    public EnumValue LocationCategory { get; set; }

    [ForeignKey(nameof(FKRegionId))]
    public LookUp RegionObject { get; set; }

    [ForeignKey(nameof(FKCityId))]
    public SubLookup CityObject { get; set; }

    [ForeignKey(nameof(FKLocationId))]
    public CapabilitiesHeadquarter Location { get; set; }

    [ForeignKey(nameof(FKServiceId))]
    public Service Service { get; set; }

    [ForeignKey(nameof(FKLinkedAccountId))]
    public LinkedAccount LinkedAccount { get; set; }
    #endregion
}
