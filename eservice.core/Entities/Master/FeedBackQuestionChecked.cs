using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Setting;

namespace core.Entities.Master;

[Table("FeedBackQuestionChecked", Schema = "Master")]
public class FeedBackQuestionChecked
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int FeedBackResultId { get; set; }

    public FeedBackResult? FeedBackResult { get; set; }

    public int QuestionId { get; set; }

    [ForeignKey("QuestionId")]
    public virtual EnumValue? Question { get; set; }
    // public ICollection<EnumValue>? Question { get; set; }
}
