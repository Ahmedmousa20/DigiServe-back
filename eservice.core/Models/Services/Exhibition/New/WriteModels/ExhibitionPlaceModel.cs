namespace core.Models.Services.Exhibition.New.WriteModels;

public class ExhibitionPlaceModel
{
    public int? FKLocationCategoryId { get; set; }
    public int? FKRegionId { get; set; }
    public int? FKCityId { get; set; }
    public int? FKLocationId { get; set; }
    public bool? IsLocationCategoryPermenant { get; set; }
}
