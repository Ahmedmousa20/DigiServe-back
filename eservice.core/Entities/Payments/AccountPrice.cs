using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Setting;

namespace core.Entities.Payments;

[Table(nameof(AccountPrice), Schema = "Payment")]
public sealed class AccountPrice : InternalTransactionEntityBase, IEntityMarker
{
    public int FkEntityTypeId { get; set; }
    public double Price { get; set; }

    [ForeignKey(nameof(FkEntityTypeId))]
    public EntityType EntityType { get; set; }
}
