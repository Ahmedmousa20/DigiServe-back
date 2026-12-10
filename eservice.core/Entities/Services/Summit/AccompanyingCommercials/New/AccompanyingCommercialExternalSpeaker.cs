using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialExternalSpeaker), Schema = nameof(Summit))]
public class AccompanyingCommercialExternalSpeaker : SummitExternalSpeaker
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial AccompanyingCommercial { get; set; }
}
