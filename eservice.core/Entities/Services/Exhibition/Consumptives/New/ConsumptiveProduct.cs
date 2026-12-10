using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptiveProduct), Schema = nameof(Exhibition))]
public class ConsumptiveProduct : TransactionEntityBase
{
    /// <summary>
    /// نوع المنتج
    /// </summary>
    public int FkProductType { get; set; }
    public int FKConsumptiveId { get; set; }

    [ForeignKey(nameof(FkProductType))]
    public LookUp ProductType { get; set; }

    [ForeignKey(nameof(FKConsumptiveId))]
    public Consumptive Consumptive { get; set; }
}
