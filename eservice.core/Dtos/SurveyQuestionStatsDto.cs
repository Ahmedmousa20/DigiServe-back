namespace core.Dtos;

public class SurveyQuestionStatsDto
{
    public int SurveyQuestionId { get; set; }
    public string? Question_Ar { get; set; }
    public string? Question_En { get; set; }

    public string? FirstValue_Ar { get; set; }
    public string? FirstValue_En { get; set; }
    public string? SecondValue_Ar { get; set; }
    public string? SecondValue_En { get; set; }
    public string? ThirdValue_Ar { get; set; }
    public string? ThirdValue_En { get; set; }

    public int TotalAnswers { get; set; }
    public int NumberOfFirstAnswers { get; set; }
    public int NumberOfSecondAnswers { get; set; }
    public int NumberOfThirdAnswers { get; set; }
}
