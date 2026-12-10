using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarSponsors), Schema = nameof(Summit))]
public class SeminarSponsors : SummitSponsors
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
