using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(InformativeMediaCoverageLevel), Schema = nameof(Exhibition))]
public class InformativeMediaCoverageLevel : ExhibitionMediaCoverageLevel
{
    public int FKInformativeId { get; set; }

    [ForeignKey(nameof(FKInformativeId))]
    public Informative Informative { get; set; }
}
