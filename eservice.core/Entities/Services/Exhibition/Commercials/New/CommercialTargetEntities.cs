using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialTargetEntities), Schema = nameof(Exhibition))]
public class CommercialTargetEntities : TransactionEntityBase
{
    /// <summary>
    /// الجهات المستهدفه للمشاركه فى المعرض
    /// </summary>
    public int FkTargetEntity { get; set; }
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FkTargetEntity))]
    public LookUp TargetEntity { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
