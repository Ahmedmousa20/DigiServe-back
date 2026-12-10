using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveHall), Schema = nameof(Exhibition))]
public class ConsumptiveHall : TransactionEntityBase
{
    public int FKHallId { get; set; }
    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
