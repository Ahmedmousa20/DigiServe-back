using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingConsumptives.New;

[Table(nameof(AccompanyingConsumptiveSponsors), Schema = nameof(Summit))]
public class AccompanyingConsumptiveSponsors : SummitSponsors
{
    public int FKAccompanyingConsumptiveId { get; set; }

    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive Accompanying { get; set; }
}
