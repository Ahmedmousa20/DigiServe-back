using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Entities.Admin.Setting;

namespace core.Entities.Setting.SurveyDetails;

[Table("SurveyResults", Schema = "Setting")]
public class SurveyResults : TransactionEntityBase
{
    public int FkSurveyQuestionId { get; set; }
    public int FkAnswerNumberId { get; set; }
    public string? Note { get; set; }
    public SurveyQuestion SurveyQuestion { get; set; }

    [ForeignKey("FkAnswerNumberId")]
    public EnumValue EnumValue { get; set; }
}
