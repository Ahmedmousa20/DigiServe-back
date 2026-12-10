using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Awarenesses.New;

[Table(nameof(AwarenessTargetGroups), Schema = nameof(Exhibition))]
public class AwarenessTargetGroups : TransactionEntityBase
{
    public int FkTargetGroup { get; set; }
    public int FkServiceId { get; set; }

    [ForeignKey(nameof(FkTargetGroup))]
    public LookUp TargetGroup { get; set; }

    [ForeignKey(nameof(FkServiceId))]
    public Awareness Awareness { get; set; }
}
