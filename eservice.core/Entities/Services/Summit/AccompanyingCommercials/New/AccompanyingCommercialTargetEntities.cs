using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialTargetEntities), Schema = nameof(Summit))]
public class AccompanyingCommercialTargetEntities : SummitTargetEntities
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Accompanying { get; set; }
}
