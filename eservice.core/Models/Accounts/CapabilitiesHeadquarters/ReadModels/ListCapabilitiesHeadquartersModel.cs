namespace core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;

public sealed class ListCapabilitiesHeadquartersModel
{
    public int Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public double TotalArea { get; set; }
    public int FKCityId { get; set; }
}
