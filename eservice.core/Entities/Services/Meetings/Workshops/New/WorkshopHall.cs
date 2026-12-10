using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;

namespace core.Entities.Services.Meetings.Workshops;

[Table(nameof(WorkshopHall), Schema = nameof(Meetings))]
public sealed class WorkshopHall : TransactionEntityBase
{
    [ForeignKey(nameof(Hall))]
    public int FKHallId { get; set; }

    [ForeignKey(nameof(Workshop))]
    public int FKWorkshopId { get; set; }
    public Hall Hall { get; set; }
    public Workshop Workshop { get; set; }
}
