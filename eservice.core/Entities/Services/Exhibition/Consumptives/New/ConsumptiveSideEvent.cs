using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveSideEvent), Schema = nameof(Exhibition))]
public class ConsumptiveSideEvent : TransactionEntityBase
{
    public string Name { get; set; }
    public string? DocId { get; set; }
    public string? DocName { get; set; }

    [StringLength(4000)]
    public string Description { get; set; }

    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
