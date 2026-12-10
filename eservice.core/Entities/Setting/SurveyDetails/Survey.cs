using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Entities.Admin.Lookup;
using core.Entities.Setting.SurveyDetails;

namespace core.Entities.Setting.SurveyTable;

[Table("Survey", Schema = "Setting")]
public class Survey : TransactionEntityBase
{
    [StringLength(500)]
    public string? Address_Ar { get; set; }

    [StringLength(500)]
    public string? Address_En { get; set; }
    public DateTime? Date_From { get; set; }
    public DateTime? Date_To { get; set; }

    [ForeignKey(nameof(MessageType))]
    public int FkMessageTypeId { get; set; }
    public MessageType? MessageType { get; set; }

    [StringLength(4000)]
    public string? Description_Ar { get; set; }

    [StringLength(4000)]
    public string? Description_En { get; set; }
    public bool? IsActive { get; set; }

    public bool? IsSendToAll { get; set; }

    public ICollection<SurveyQuestion> Questions { get; set; } = new List<SurveyQuestion>();

    //public bool IsSendToStackholder { get; set; }
}
