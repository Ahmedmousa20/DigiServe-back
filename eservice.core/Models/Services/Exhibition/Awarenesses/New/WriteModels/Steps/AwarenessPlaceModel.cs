using core.Models.Services.Exhibition.New.WriteModels;

namespace core.Models.Services.Exhibition.Awarenesses.New.Steps;

public class AwarenessPlaceModel : ExhibitionPlaceModel
{
    public int? NumberOfDisplayAreas { get; set; }
    public decimal? EventVenueSpace { get; set; }
    public string? Region { get; set; }
    public string? City { get; set; }
    public string? Neighborhood { get; set; }
    public string? Street { get; set; }
    public string? LocationDescription { get; set; }
    public string? LocationLink { get; set; }

    public ICollection<AwarenessHallModel> Halls { get; set; } = new List<AwarenessHallModel>();
}
