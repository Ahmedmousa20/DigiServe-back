using core.Models.Services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.New.WriteModels;

// المكان المستطيف
public record MeetingHostPlaceModel
{
    public int? FKRegionId { get; init; }
    public int? FKCityId { get; init; }
    public int? FKLocationCategoryId { get; init; }
    public int? FKLocationId { get; init; }
    public double? NumberRegions { get; init; }
    public double? AmountOfRentedArea { get; init; }
    public double? EventVenueSpace { get; set; }

    public List<MeetingWriteHallModel> HallIds { get; set; }

    public MeetingHostPlaceModel(
        int fkRegionId,
        int fkCityId,
        int fkLocationCategoryId,
        int fkLocationId,
        double numberRegions,
        double amountOfRentedArea,
        List<MeetingWriteHallModel> hallIds
    )
    {
        FKRegionId = fkRegionId;
        FKCityId = fkCityId;
        FKLocationCategoryId = fkLocationCategoryId;
        FKLocationId = fkLocationId;
        NumberRegions = numberRegions;
        AmountOfRentedArea = amountOfRentedArea;
        HallIds = hallIds;
    }

    public MeetingHostPlaceModel()
    {
        HallIds = new List<MeetingWriteHallModel>();
    }
}
