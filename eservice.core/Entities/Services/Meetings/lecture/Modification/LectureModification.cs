using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using LectureEntity = core.Entities.Services.Meetings.Lecture.New.Lecture;

namespace core.Entities.Services.Meetings.Lecture.Modification;

[Table("Lecture_Modification", Schema = nameof(Meetings))]
[Index(nameof(RequestNumber), IsUnique = true)]
public class LectureModification : MeetingRequestModification, IModelMarker
{
    public LectureModification() { }

    public ICollection<LectureModificationHall>? LectureModificationHalls { get; set; } =
        new List<LectureModificationHall>();

    [ForeignKey(nameof(Lecture))]
    public int FkLectureId { get; set; }
    public LectureEntity Lecture { get; set; }
}
