
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using Core.Entities;

namespace core.Entities.Services.Meetings.Lecture.Modification;
[Table(nameof(LectureModificationHall), Schema = nameof(Meetings))]
public sealed class LectureModificationHall : TransactionEntityBase
{
    public int FKHallId { get; set; }

    public int FKLectureModificationId { get; set; }

    [ForeignKey(nameof(FKHallId))]
    public Hall Hall { get; set; }

    [ForeignKey(nameof(FKLectureModificationId))]
    public LectureModification LectureModification { get; set; }
}
