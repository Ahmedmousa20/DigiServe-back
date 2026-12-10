using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class LookupFilterParams : BaseFilterParams
{
    public string? LookupAr { get; set; }
    public string? LookupEn { get; set; }
    public bool? IsActive { get; set; }
    public int? FkLookupTypeId { get; set; }
    public override string Schema => "Lookup";
}
