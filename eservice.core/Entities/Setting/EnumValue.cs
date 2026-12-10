using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Setting;

[Table("EnumValue", Schema = "Setting")]
public class EnumValue : TransactionEntityBase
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

    [StringLength(250)]
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public int FkEnumMainId { get; set; }
}
