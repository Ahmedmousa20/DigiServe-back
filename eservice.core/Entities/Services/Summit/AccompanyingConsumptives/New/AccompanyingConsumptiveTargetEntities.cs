using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.New;

[Table(nameof(AccompanyingConsumptiveTargetEntities), Schema = nameof(Summit))]
public class AccompanyingConsumptiveTargetEntities : SummitTargetEntities
{
    public int FKAccompanyingConsumptiveId { get; set; }

    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive Accompanying { get; set; }
}
