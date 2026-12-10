using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Setting;

namespace core.Entities.Master;

[Table("FeedBack", Schema = "Master")]
public class FeedBack : IEntityMarker
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int? FkFeedBackId { get; set; }

    [ForeignKey("FkFeedBackId")]
    public EnumValue? Feedbackpage { get; set; }

    public bool IsChecked { get; set; }

    public DateTime CreationDate { get; set; }

    [Timestamp]
    public byte[] ConcurrencyUpdateVersion { get; set; } = null!;
}
