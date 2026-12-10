using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialMediaCoverageLevel), Schema = nameof(Exhibition))]
public class CommercialMediaCoverageLevel : ExhibitionMediaCoverageLevel
{
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
