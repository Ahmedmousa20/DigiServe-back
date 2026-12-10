using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Awarenesses.New;

[Table(nameof(AwarenessPaymentMethods), Schema = nameof(Exhibition))]
public class AwarenessPaymentMethods : TransactionEntityBase
{
    public int? FkPaymentMethod { get; set; }
    public int FkServiceId { get; set; }

    [ForeignKey(nameof(FkPaymentMethod))]
    public LookUp TargetGroup { get; set; }

    [ForeignKey(nameof(FkServiceId))]
    public Awareness Awareness { get; set; }
}
