using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Exhibition.Awarenesses.New;

[Table(nameof(AwarenessHall), Schema = nameof(Exhibition))]
public class AwarenessHall : TransactionEntityBase
{
    public int FKHallId { get; set; }
    public int FKAwarenessId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKAwarenessId))]
    public Awareness Awareness { get; set; }
}
