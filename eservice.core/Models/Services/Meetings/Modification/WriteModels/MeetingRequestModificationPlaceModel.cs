using core.Models.Services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Modification.WriteModels;

public sealed class MeetingRequestModificationPlaceModel : IModelMarker
{
    public int? FKRegionId { get; init; }
    public int? FKCityId { get; init; }
    public int? FKLocationCategoryId { get; init; }
    public int? FKLocationId { get; init; }
    public double? AmountOfRentedArea { get; init; }
    public double? NumberRegions { get; init; }
    public double? EventVenueSpace { get; set; }
    public List<MeetingWriteHallModel> HallIds { get; set; }
}
