using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.Seminars.New;

[Table(nameof(SeminarTargetGroups), Schema = nameof(Summit))]
public class SeminarTargetGroups : SummitTargetGroup
{
    public int FKSeminarId { get; set; }

    [ForeignKey(nameof(FKSeminarId))]
    public Seminar Seminar { get; set; }
}
