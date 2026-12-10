using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Core.Entities.Admin.Setting;

namespace core.Entities.Setting;

[Table("NonObjection", Schema = "Setting")]
public class NonObjection : TransactionEntityBase
{
    [Required, MaxLength(200)]
    public string NameEn { get; set; }

    [Required, MaxLength(200)]
    public string NameAr { get; set; }

    [ForeignKey(nameof(EnumValue))]
    public int FkCategoryEntityId { get; set; }
    public EnumValue? EnumValue { get; set; }

    [MaxLength(1000)]
    [EmailAddress]
    public string Email { get; set; }
    public bool IsActive { get; set; }
}
