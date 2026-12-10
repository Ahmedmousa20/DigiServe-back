using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveMediaCoverageLevel), Schema = nameof(Exhibition))]
public class ConsumptiveMediaCoverageLevel : ExhibitionMediaCoverageLevel
{
    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
