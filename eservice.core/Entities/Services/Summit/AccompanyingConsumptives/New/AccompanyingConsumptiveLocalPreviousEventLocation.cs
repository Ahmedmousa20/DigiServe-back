using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.New;

[Table(nameof(AccompanyingConsumptiveLocalPreviousEventLocation), Schema = nameof(Summit))]
public class AccompanyingConsumptiveLocalPreviousEventLocation : SummitLocalPreviousEventLocation
{
    public int FKAccompanyingConsumptiveId { get; set; }

    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive AccompanyingConsumptive { get; set; }
}
