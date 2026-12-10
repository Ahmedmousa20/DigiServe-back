using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Master;

[Table("Rate", Schema = "Master")]
public class Rate : IEntityMarker
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public int RateNumber { get; set; }

    public string Reason { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreationDate { get; set; }
}
