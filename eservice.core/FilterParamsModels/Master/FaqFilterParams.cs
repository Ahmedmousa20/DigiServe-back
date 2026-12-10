using Core.FilterParamsModels;

namespace core.FilterParamsModels.Master;

public class FaqFilterParams : BaseFilterParams
{
    public string? FaqQuestion { get; set; }
    public string? FaqQuestionAr { get; set; }
    public string? FaqAnswer { get; set; }
    public string? FaqAnswerAr { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Master";
}
