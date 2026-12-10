using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Master;

namespace core.Entities.Setting;

[Table(nameof(SystemSetting), Schema = nameof(Setting))]
public class SystemSetting : TransactionEntityBase
{
    public int? TypeId { get; set; }

    [ForeignKey(nameof(TypeId))]
    public Service? Service { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public int Value { get; set; }
    public string? Key { get; set; }
}
