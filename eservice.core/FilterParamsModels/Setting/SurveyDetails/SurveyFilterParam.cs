using Core.FilterParamsModels;

namespace core.FilterParamsModels.Setting.SurveyDetails;

public class SurveyFilterParam : BaseFilterParams
{
    public string? Address_Ar { get; set; }
    public string? Address_En { get; set; }
    public DateTime? Date_From { get; set; }
    public DateTime? Date_To { get; set; }
    public int? FkMessageTypeId { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Setting";
}
