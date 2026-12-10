using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class CityFilterParams : BaseFilterParams
{
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public bool? IsActive { get; set; }
    public int? FkCountryId { get; set; }
    public int? FkRegionId { get; set; }
    public string? CountryKey { get; set; }
    public override string Schema => "Lookup";
}
