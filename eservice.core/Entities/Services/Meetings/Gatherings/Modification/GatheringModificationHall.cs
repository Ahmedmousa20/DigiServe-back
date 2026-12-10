using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities;

namespace core.Entities.Services.Meetings.Gatherings.Modification;

[Table(nameof(GatheringModificationHall), Schema = nameof(Meetings))]
public sealed class GatheringModificationHall : TransactionEntityBase
{
    public int FKHallId { get; set; }

    public int FKGatheringModificationId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKGatheringModificationId))]
    public GatheringModification GatheringModification { get; set; }
}
