using Core.Entities;

namespace core.Models.Setting.SurveyDetails;

public class SurveyQuestionModel : TransactionEntityBaseWithoutReleations
{
    public string? Question_Ar { get; set; }
    public string? Question_En { get; set; }
    public string? FirstValue_Ar { get; set; }
    public string? FirstValue_En { get; set; }
    public string? SecondValue_Ar { get; set; }
    public string? SecondValue_En { get; set; }
    public string? ThirdValue_En { get; set; }
    public string? ThirdValue_Ar { get; set; }
    public int? FkSurveyId { get; set; }
    public bool IsAddNewField { get; set; }
    public SurveyModel? Survey { get; set; }
}
