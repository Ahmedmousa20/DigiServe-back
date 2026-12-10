using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Setting;

namespace core.Entities.Master;

[Table("FeedBackResult", Schema = "Master")]
public class FeedBackResult : IEntityMarker
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int PageId { get; set; }

    [ForeignKey("PageId")]
    public EnumValue? Page { get; set; }

    public bool IsHelpful { get; set; }

    [MaxLength]
    public string? Reason { get; set; }

    public DateTime CreationDate { get; set; }

    [ForeignKey("FeedBackResultId")]
    public ICollection<FeedBackQuestionChecked>? FeedBackQuestionChecked { get; set; }
}
