using core.Models.services.Summit;

namespace core.Models.Services.Summit.Modification;

public class SummitModificationPlaceModel
{
    public int? NumberOfDisplayAreas { get; set; }
    public decimal? EventVenueSpace { get; set; }
    public decimal? AmountOfRentedSpace { get; set; }
    public string? LocationLink { get; set; }
    public string? EventLayoutDocId { get; set; }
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
    public int? NumberRegions { get; set; }
    public int? FKLocationCategoryId { get; set; }
    public int? FKRegionId { get; set; }
    public int? FKCityId { get; set; }
    public int? FKLocationId { get; set; }
    public bool? IsLocationCategoryPermenant { get; set; }
    public List<SummitHallModel> Halls { get; set; } = new List<SummitHallModel>();
    /// <summary>
    ///   الحى
    /// </summary>
    public string? Neighborhood { get; set; }

    /// <summary>
    ///   الشارع
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    ///   وصف الموقع
    /// </summary>
    public string? LocationDescription { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }


}
