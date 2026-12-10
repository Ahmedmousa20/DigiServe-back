using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialLocalPreviousEventLocation), Schema = nameof(Summit))]
public class AccompanyingCommercialLocalPreviousEventLocation : SummitLocalPreviousEventLocation
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Accompanying { get; set; }
}
