using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarMediaCoverageLevel), Schema = nameof(Summit))]
public class SeminarMediaCoverageLevel : SummitMediaCoverageLevel
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
