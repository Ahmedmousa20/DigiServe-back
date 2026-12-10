using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Setting.SurveyTable;

namespace core.Entities.Setting.SurveyDetails;

[Table("SurveyQuestion", Schema = "Setting")]
public class SurveyQuestion : TransactionEntityBase
{
    [StringLength(500)]
    public string? Question_Ar { get; set; }

    [StringLength(500)]
    public string? Question_En { get; set; }

    [StringLength(500)]
    public string? FirstValue_Ar { get; set; }

    [StringLength(500)]
    public string? FirstValue_En { get; set; }

    [StringLength(500)]
    public string? SecondValue_Ar { get; set; }

    [StringLength(500)]
    public string? SecondValue_En { get; set; }

    [StringLength(500)]
    public string? ThirdValue_En { get; set; }

    [StringLength(500)]
    public string? ThirdValue_Ar { get; set; }

    [StringLength(500)]
    [ForeignKey(nameof(Survey))]
    public int FkSurveyId { get; set; }
    public Survey Survey { get; set; } = null!;
    public bool IsAddNewField { get; set; }

    [ForeignKey("FkSurveyQuestionId")]
    public ICollection<SurveyResults> SurveyResults { get; set; }
}
