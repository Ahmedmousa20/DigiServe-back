using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Setting;

[Table("EnumMain", Schema = "Setting")]
public class EnumMain : TransactionEntityBase
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Key]
    public new int Id { get; set; }

    [StringLength(250)]
    [Required]
    public string Name { get; set; }

    [StringLength(250)]
    [Required]
    public string NameAr { get; set; }

    public string? Note { get; set; }
    public bool IsActive { get; set; }

    [ForeignKey("FkEnumMainId")]
    public ICollection<EnumValue> EnumValues { get; set; }
}
