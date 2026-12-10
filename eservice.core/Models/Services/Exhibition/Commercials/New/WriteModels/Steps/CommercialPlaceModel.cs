using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;

public class CommercialPlaceModel : ExhibitionPlaceModel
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
    public List<CommercialHallModel> Halls { get; set; } = new List<CommercialHallModel>();
    public int? NumberRegions { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع
    /// </summary>
    public string SiteOwnerApprovalDocId { get; set; }
}
