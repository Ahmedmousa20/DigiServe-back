using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Exhibition.Commercials.New;

[Table(nameof(CommercialProduct), Schema = nameof(Exhibition))]
public class CommercialProduct : TransactionEntityBase
{
    /// <summary>
    /// نوع المنتج
    /// </summary>
    public string ProductType { get; set; }

    /// <summary>
    /// نسبه المشاركه
    /// </summary>
    public string ParticipationRate { get; set; }
    public int FKCommercialId { get; set; }

    [ForeignKey(nameof(FKCommercialId))]
    public Commercial Commercial { get; set; }
}
