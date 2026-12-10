using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class MessageTypeFilterParams : BaseFilterParams
{
    public string? MessageCode { get; set; }
    public string? MessageTypeE { get; set; }
    public string? MessageTypeAr { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Lookup";
}
