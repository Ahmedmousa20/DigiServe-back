using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(InformativeRequestFiles), Schema = nameof(Exhibition))]
public class InformativeRequestFiles : ExhibitionRequestFiles
{
    public int FkInformativeId { get; set; }

    [ForeignKey(nameof(FkInformativeId))]
    public Informative Informative { get; set; }
}
