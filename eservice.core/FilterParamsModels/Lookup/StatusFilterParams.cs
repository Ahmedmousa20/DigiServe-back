using Core.FilterParamsModels;

namespace core.FilterParamsModels.Lookup;

public class StatusFilterParams : BaseFilterParams
{
    public bool? IsActive { get; set; }
    public string? StatusIds { get; set; }
    public override string Schema => "Lookup_Status_GetAllStatusByIds";
}
