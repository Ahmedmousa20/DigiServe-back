using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities;

namespace core.Entities.Services.Meetings.Lecture.New;
[Table(nameof(LectureHall), Schema = nameof(Meetings))]
public sealed class LectureHall : TransactionEntityBase
{
    [ForeignKey(nameof(Hall))]
    public int FKHallId { get; set; }

    [ForeignKey(nameof(Lecture))]
    public int FKLectureId { get; set; }
    public Hall Hall { get; set; }
    public Lecture Lecture { get; set; }
}
