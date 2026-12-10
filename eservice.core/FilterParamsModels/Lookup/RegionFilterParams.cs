using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class RegionFilterParams : BaseFilterParams
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
    public int? FkCountryId { get; set; }
    public override string Schema => "Lookup";
}
