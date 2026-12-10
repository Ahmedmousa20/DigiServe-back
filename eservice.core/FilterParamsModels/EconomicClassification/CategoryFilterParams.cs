using Core.FilterParamsModels;

namespace core.FilterParamsModels.EconomicClassification;

public class CategoryFilterParams : BaseFilterParams
{
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public bool? IsActive { get; set; }
    public int FKClassificationGroupId { get; set; }

    public override string Schema => "EconomicClassification";
}
