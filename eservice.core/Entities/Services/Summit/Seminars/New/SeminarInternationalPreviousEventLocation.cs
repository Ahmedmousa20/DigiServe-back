using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarInternationalPreviousEventLocation), Schema = nameof(Summit))]
public class SeminarInternationalPreviousEventLocation : SummitInternationalPreviousEventLocation
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
