using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveTargetGroups), Schema = nameof(Exhibition))]
public class ConsumptiveTargetGroups : TransactionEntityBase
{
    /// <summary>
    /// الفئات المستهدفة
    /// </summary>
    public int FkTargetGroup { get; set; }

    [ForeignKey(nameof(FkTargetGroup))]
    public LookUp TargetGroup { get; set; }

    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
