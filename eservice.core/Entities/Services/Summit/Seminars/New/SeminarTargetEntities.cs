using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarTargetEntities), Schema = nameof(Summit))]
public class SeminarTargetEntities : SummitTargetEntities
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
