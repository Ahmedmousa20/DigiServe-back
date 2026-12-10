using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveTargetEntities), Schema = nameof(Exhibition))]
public class ConsumptiveTargetEntities : TransactionEntityBase
{
    /// <summary>
    /// الجهات المستهدفه للمشاركه فى المعرض
    /// </summary>
    public int FkTargetEntity { get; set; }
    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FkTargetEntity))]
    public LookUp TargetEntity { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
