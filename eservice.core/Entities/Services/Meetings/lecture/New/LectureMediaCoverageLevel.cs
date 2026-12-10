using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Meetings.Lecture.New;

[Table(nameof(LectureMediaCoverageLevel), Schema = nameof(Meetings))]
public class LectureMediaCoverageLevel : MeetingMediaCoverageLevel
{
    public int FKLectureId { get; set; }

    [ForeignKey(nameof(FKLectureId))]
    public Lecture Lecture { get; set; }
}
