using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Lookup;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using Core.Entities;

namespace core.Entities.Services.Summit.AccompanyingCommercials.New;

[Table(nameof(AccompanyingConsumptiveProduct), Schema = nameof(Summit))]
public class AccompanyingConsumptiveProduct : TransactionEntityBase
{
    /// <summary>
    /// نوع المنتج
    /// </summary>
    public int FkProductType { get; set; }
    public int FKAccompanyingConsumptiveId { get; set; }

    [ForeignKey(nameof(FkProductType))]
    public LookUp ProductType { get; set; }

    [ForeignKey(nameof(FKAccompanyingConsumptiveId))]
    public AccompanyingConsumptive Consumptive { get; set; }
}
