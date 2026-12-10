using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialInternalSpeaker), Schema = nameof(Summit))]
public class AccompanyingCommercialInternalSpeaker : SummitInternalSpeaker
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Accompanying { get; set; }
}
