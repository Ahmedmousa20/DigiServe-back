using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingCommercialProduct), Schema = nameof(Summit))]
public class AccompanyingCommercialProduct : TransactionEntityBase
{
    /// <summary>
    /// نوع المنتج
    /// </summary>
    public string ProductType { get; set; }

    /// <summary>
    /// نسبه المشاركه
    /// </summary>
    public string ParticipationRate { get; set; }
    public int FKAccompanyingCommercialId { get; set; }

    [ForeignKey(nameof(FKAccompanyingCommercialId))]
    public AccompanyingCommercial Commercial { get; set; }
}
