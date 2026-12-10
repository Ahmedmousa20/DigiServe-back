using System.ComponentModel.DataAnnotations.Schema;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialRequestFiles), Schema = nameof(Exhibition))]
public class CommercialRequestFiles : ExhibitionRequestFiles
{
    public int FKTradeId { get; set; }

    [ForeignKey(nameof(FKTradeId))]
    public Commercial Trade { get; set; }
}
