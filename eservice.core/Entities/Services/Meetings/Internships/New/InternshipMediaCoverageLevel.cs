using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Meetings.Internships.New;

[Table(nameof(InternshipMediaCoverageLevel), Schema = nameof(Meetings))]
public sealed class InternshipMediaCoverageLevel : MeetingMediaCoverageLevel
{
    public int FKInternshipId { get; set; }

    [ForeignKey(nameof(FKInternshipId))]
    public Internship Internship { get; set; }
}
