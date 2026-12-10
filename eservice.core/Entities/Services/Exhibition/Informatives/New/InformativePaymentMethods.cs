using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using core.Entities.Lookup;

namespace core.Entities.Services.Exhibition.Informatives.New;

[Table(nameof(InformativePaymentMethods), Schema = nameof(Exhibition))]
public class InformativePaymentMethods : TransactionEntityBase
{
    /// <summary>
    ///  طريقة الدفع
    /// </summary>
    public int? FkPaymentMethod { get; set; }
    public int FkServiceId { get; set; }

    [ForeignKey(nameof(FkPaymentMethod))]
    public LookUp PaymentMethod { get; set; }

    [ForeignKey(nameof(FkServiceId))]
    public Informative Informative { get; set; }
}
