using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit;

[Table(nameof(SummitTargetGroup), Schema = nameof(Summit))]
public class SummitTargetGroup : TransactionEntityBase
{
    /// <summary>
    /// الفئات المستهدفة
    /// </summary>
    public int FkTargetGroup { get; set; }

    [ForeignKey(nameof(FkTargetGroup))]
    public LookUp TargetGroup { get; set; }
}
