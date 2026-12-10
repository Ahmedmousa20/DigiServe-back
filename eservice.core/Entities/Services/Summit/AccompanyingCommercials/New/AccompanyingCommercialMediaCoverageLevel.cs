using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialMediaCoverageLevel), Schema = nameof(Summit))]
public class AccompanyingCommercialMediaCoverageLevel : SummitMediaCoverageLevel
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Accompanying { get; set; }
}
