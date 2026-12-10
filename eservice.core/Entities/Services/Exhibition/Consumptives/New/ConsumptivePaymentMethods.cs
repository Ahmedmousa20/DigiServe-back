using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Consumptives.New;

[Table(nameof(ConsumptivePaymentMethods), Schema = nameof(Exhibition))]
public class ConsumptivePaymentMethods : TransactionEntityBase
{
    /// <summary>
    ///  طريقة الدفع
    /// </summary>
    public int? FkPaymentMethod { get; set; }
    public int FkServiceId { get; set; }

    [ForeignKey(nameof(FkPaymentMethod))]
    public LookUp PaymentMethod { get; set; }

    [ForeignKey(nameof(FkServiceId))]
    public Consumptive Consumptive { get; set; }
}
