using Core.FilterParamsModels;

namespace core.FilterParamsModels.Setting;
public class SystemSettingFilterParams : BaseFilterParams, IModelMarker
{
    public int? TypeId { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public int? Value { get; set; }

    public override string Schema => "Setting";
}
