using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Meetings.Gatherings.New;

[Table(nameof(GatheringHall), Schema = nameof(Meetings))]
public sealed class GatheringHall : TransactionEntityBase
{
    [ForeignKey(nameof(Hall))]
    public int FKHallId { get; set; }

    [ForeignKey(nameof(Gathering))]
    public int FKGatheringId { get; set; }

    public Hall Hall { get; set; }
    public Gathering Gathering { get; set; }
}
