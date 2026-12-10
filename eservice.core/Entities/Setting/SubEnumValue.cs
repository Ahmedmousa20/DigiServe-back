using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Entities.Admin.Setting;

namespace core.Entities.Setting;

[Table("SubEnumValue", Schema = "Setting")]
public class SubEnumValue : TransactionEntityBase
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Key]
    public new int Id { get; set; }

    [StringLength(250)]
    [Required]
    public string NameAr { get; set; }

    [StringLength(250)]
    [Required]
    public string NameEn { get; set; }

    public bool IsActive { get; set; }

    public int FkEnumValueId { get; set; }

    [ForeignKey(nameof(FkEnumValueId))]
    public EnumValue EnumValue { get; set; }
}
