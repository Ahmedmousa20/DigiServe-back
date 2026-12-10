using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class SublookupFilterParams : BaseFilterParams
{
    public string? SubLookupAr { get; set; }
    public string? SubLookupEn { get; set; }
    public bool? IsActive { get; set; }
    public int FkLookupId { get; set; }
    public override string Schema => "Lookup";
}
