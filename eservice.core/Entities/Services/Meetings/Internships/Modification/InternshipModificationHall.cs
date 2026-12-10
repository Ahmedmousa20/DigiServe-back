using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities;

namespace core.Entities.Services.Meetings.Internships.Modification;

[Table(nameof(InternshipModificationHall), Schema = nameof(Meetings))]
public sealed class InternshipModificationHall : TransactionEntityBase
{
    public int FKHallId { get; set; }

    public int FKInternshipModificationId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKInternshipModificationId))]
    public InternshipModification InternshipModification { get; set; }
}
