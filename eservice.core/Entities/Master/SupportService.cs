using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Setting;

namespace core.Entities.Master;

[Table("SupportService", Schema = "Master")]
public class SupportService : TransactionEntityBase
{
    [StringLength(250)]
    public string? NameAr { get; set; }

    [StringLength(250)]
    public string? Name { get; set; }

    [StringLength(1500)]
    public string? Icon { get; set; }

    [Required]
    public int FkEntityTypeId { get; set; }

    [ForeignKey(nameof(FkEntityTypeId))]
    public EntityType? EntityType { get; set; }
}
