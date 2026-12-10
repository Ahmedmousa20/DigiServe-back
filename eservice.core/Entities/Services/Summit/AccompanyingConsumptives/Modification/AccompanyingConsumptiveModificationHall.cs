using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.Modification;

[Table(nameof(AccompanyingConsumptiveModificationHall), Schema = nameof(Summit))]
public sealed class AccompanyingConsumptiveModificationHall : TransactionEntityBase
{
    public int AccompanyingConsumptiveModificationId { get; set; }
    public AccompanyingConsumptiveModification AccompanyingConsumptiveModification { get; set; } = null!;

    public int FKHallId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }
}
