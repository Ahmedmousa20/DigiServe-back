using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.New;

[Table(nameof(AccompanyingConsumptiveExternalSpeaker), Schema = nameof(Summit))]
public class AccompanyingConsumptiveExternalSpeaker : SummitExternalSpeaker
{
    public int FKAccompanyingConsumptiveId { get; set; }

    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive AccompanyingConsumptive { get; set; }
}
