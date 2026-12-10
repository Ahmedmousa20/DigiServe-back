using Core.Entities;

namespace core.Models.Setting.SurveyDetails;

public class SurveyModel : TransactionEntityBaseWithoutReleations
{
    public string? Address_Ar { get; set; }
    public string? Address_En { get; set; }
    public DateTime? Date_From { get; set; }
    public DateTime? Date_To { get; set; }
    public int FkMessageTypeId { get; set; }
    public string? Description_Ar { get; set; }
    public string? Description_En { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsSendToAll { get; set; }
    public string? MessageTypeE { get; set; }
    public string? MessageTypeAr { get; set; }
    public ICollection<SurveyQuestionModel>? Questions { get; set; }

    // public bool? IsSendToStackholder { get; set; }
}
