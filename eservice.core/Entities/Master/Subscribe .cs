using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Master;

[Table("Subscribe", Schema = "Master")]
public class Subscribe
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    public DateTime CreationDate { get; set; }

    public string Email { get; set; }
    public bool IsActive { get; set; } = true;
    public byte[] ConcurrencyUpdateVersion { get; set; } = null!;
}
