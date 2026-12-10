using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Summit;

[Table(nameof(SummitTargetEntities), Schema = nameof(Summit))]
public class SummitTargetEntities : TransactionEntityBase
{
    /// <summary>
    /// الجهات المستهدفه للمشاركه فى المعرض
    /// </summary>
    public int? FkTargetEntity { get; set; }

    [ForeignKey(nameof(FkTargetEntity))]
    public LookUp TargetEntity { get; set; }
}
