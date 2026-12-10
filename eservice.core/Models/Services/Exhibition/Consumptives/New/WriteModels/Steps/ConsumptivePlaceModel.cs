using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;

public class ConsumptivePlaceModel : ExhibitionPlaceModel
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
    public int? NumberRegions { get; set; }

    /// <summary>
    /// موافقة صاحب الموقع (ان وجد)1
    /// </summary>
    public string? SiteOwnerApprovalDocId { get; set; }
    public List<ConsumptiveHallModel> Halls { get; set; } = new List<ConsumptiveHallModel>();
}
