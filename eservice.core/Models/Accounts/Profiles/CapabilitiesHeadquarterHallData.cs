namespace core.Models.Accounts.Profiles;

public sealed class CapabilitiesHeadquarterHallData
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public string? SubCategoryNameAr { get; set; }
    public string? SubCategoryNameEn { get; set; }
    public double TotalArea { get; set; }
    public int Capacity { get; set; }

    //public List<CapabilitiesHeadquarterHallServiceData> HallServices { get; set; }
    //public List<CapabilitiesHeadquarterHallFeatureData> HallFeatures { get; set; }
    public List<CapabilitiesHeadquarterHallGalleryData> HallGalleries { get; set; }
}
