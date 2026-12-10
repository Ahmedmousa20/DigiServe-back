using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarHall), Schema = nameof(Summit))]
public class SeminarHall : SummitHall
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
