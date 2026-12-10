using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialTargetGroups), Schema = nameof(Exhibition))]
public class CommercialTargetGroups : TransactionEntityBase
{
    /// <summary>
    /// الفئات المستهدفة
    /// </summary>
    public int FkTargetGroup { get; set; }

    [ForeignKey(nameof(FkTargetGroup))]
    public LookUp TargetGroup { get; set; }

    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
