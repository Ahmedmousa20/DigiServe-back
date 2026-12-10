using Core.FilterParamsModels;

namespace core.FilterParamsModels.Setting;

public class EntityTypeFilterParams : BaseFilterParams
{
    public string? Name { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Setting";
}
