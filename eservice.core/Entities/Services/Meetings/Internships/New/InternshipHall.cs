using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities;

namespace core.Entities.Services.Meetings.Internships.New;

[Table(nameof(InternshipHall), Schema = nameof(Meetings))]
public sealed class InternshipHall : TransactionEntityBase
{
    public int FKHallId { get; set; }

    public int FKInternshipId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKInternshipId))]
    public Internship Internship { get; set; }
}
