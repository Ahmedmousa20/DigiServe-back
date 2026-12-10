using Core.FilterParamsModels;

namespace core.FilterParamsModels.EconomicClassification;

public class EconomicSectionFilterParams : BaseFilterParams
{
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "EconomicClassification";
}
