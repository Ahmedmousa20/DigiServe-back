using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Awarenesses.New;

[Table(nameof(AwarenessPaymentMethods), Schema = nameof(Exhibition))]
public class AwarenessProductServiceType : TransactionEntityBase
{
    public int FkAwarenessId { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }

    [ForeignKey(nameof(FkAwarenessId))]
    public Awareness Awareness { get; set; }
}
