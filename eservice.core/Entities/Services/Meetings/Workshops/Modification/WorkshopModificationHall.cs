using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Meetings.Workshops.Modification;

[Table(nameof(WorkshopModificationHall), Schema = nameof(Meetings))]
public sealed class WorkshopModificationHall : TransactionEntityBase
{
    public int FKHallId { get; set; }

    public int FKWorkshopModificationId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKWorkshopModificationId))]
    public WorkshopModification WorkshopModification { get; set; }
}
