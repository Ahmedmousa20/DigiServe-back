using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialInternationalPreviousEventLocation), Schema = nameof(Summit))]
public class AccompanyingCommercialInternationalPreviousEventLocation : SummitInternationalPreviousEventLocation
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Accompanying { get; set; }
}
