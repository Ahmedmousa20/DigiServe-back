using Core.FilterParamsModels;

namespace core.FilterParamsModels.EconomicClassification;

public class CalssificationGroupFilterParamas : BaseFilterParams
{
    public string? NameAr { get; set; }
    public string? Name { get; set; }
    public int SectionId { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "EconomicClassification";
}
