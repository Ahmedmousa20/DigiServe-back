using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarSideEvent), Schema = nameof(Summit))]
public class SeminarSideEvent : SummitSideEvent
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
