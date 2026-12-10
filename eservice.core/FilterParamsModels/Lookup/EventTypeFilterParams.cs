using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class EventTypeFilterParams : BaseFilterParams
{
    public string? EventTypeE { get; set; }
    public string? EventTypeAr { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Lookup";
}
