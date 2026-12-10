using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Consumptives.Modification;

[Table(nameof(ConsumptiveModificationHall), Schema = nameof(Exhibition))]
public sealed class ConsumptiveModificationHall : TransactionEntityBase
{
    public int ConsumptiveModificationId { get; set; }
    public ConsumptiveModification ConsumptiveModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
