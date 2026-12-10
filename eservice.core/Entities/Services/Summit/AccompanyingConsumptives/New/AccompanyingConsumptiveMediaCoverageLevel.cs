using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.New;

[Table(nameof(AccompanyingConsumptiveMediaCoverageLevel), Schema = nameof(Summit))]
public class AccompanyingConsumptiveMediaCoverageLevel : SummitMediaCoverageLevel
{
    public int FKAccompanyingConsumptiveId { get; set; }

    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive AccompanyingConsumptive { get; set; }
}
