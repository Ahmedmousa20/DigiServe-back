using core.Models.Services.Exhibition.New.WriteModels;
using core.Models.services.Summit;

namespace core.Models.Services.Summit.Steps;

public class SummitPlaceModel : ExhibitionPlaceModel
{
    public int? NumberOfDisplayAreas { get; set; }
    public decimal? EventVenueSpace { get; set; }
    public decimal? AmountOfRentedSpace { get; set; }
    public string? WorkplanDocId { get; set; }
    public string? BokkEventLocationDocId { get; set; }
    public string? GeneralEventPlanDocId { get; set; }
    public string? Neighborhood { get; set; }
    public string? Street { get; set; }
    public string? LocationDescription { get; set; }
    public string? LocationLink { get; set; }
    public string? EventLayoutDocId { get; set; }
    public string? MunicipalLicenseDocId { get; set; }
    public List<SummitHallModel> Halls { get; set; } = new List<SummitHallModel>();
    public int? NumberRegions { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }

    /// <summary>
    ///  مرفق الدفاع المدني
    /// </summary>
    public string? CivilDefenseDocId { get; set; }

    /// <summary>
    ///   لمعرفه هل تصنيف الموقع تابع للدائم او للمؤقت
    /// </summary>
    public bool IsLocationCategoryPermenant { get; set; }
}
