using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialTargetGroup), Schema = nameof(Summit))]
public class AccompanyingCommercialTargetGroup : SummitTargetGroup
{
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Accompanying { get; set; }
}
