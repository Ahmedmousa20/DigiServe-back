using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.services.Exhibition.Informatives.Steps;

public class InformativePlaceModel : ExhibitionPlaceModel
{
    public int? NumberOfDisplayAreas { get; set; }
    public decimal? EventVenueSpace { get; set; }
    public decimal? AmountOfRentedSpace { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? Neighborhood { get; set; }
    public string? Street { get; set; }
    public string? LocationDescription { get; set; }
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
    public List<InformativeHallModel> Halls { get; set; }
    public int? NumberRegions { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع
    /// </summary>
    public string SiteOwnerApprovalDocId { get; set; }
}
