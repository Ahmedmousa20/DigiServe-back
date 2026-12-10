using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(InformativeTargetGroups), Schema = nameof(Exhibition))]
public class InformativeTargetGroups : TransactionEntityBase
{
    /// <summary>
    /// الفئات المستهدفة
    /// </summary>
    public int FkTargetGroup { get; set; }
    public int FkServiceId { get; set; }

    [ForeignKey(nameof(FkTargetGroup))]
    public LookUp TargetGroup { get; set; }

    [ForeignKey(nameof(FkServiceId))]
    public Informative InformativeTargetGroupsInformative { get; set; }
}
