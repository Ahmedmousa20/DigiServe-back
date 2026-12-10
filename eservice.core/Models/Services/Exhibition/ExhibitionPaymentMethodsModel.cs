using Core.Entities;
using core.Models.Admin.Lookup;

namespace core.Models.services.Exhibition;

public class ExhibitionPaymentMethodsModel : TransactionEntityBaseWithoutReleations
{
    public int? FkPaymentMethod { get; set; }
    public int FkServiceId { get; set; }
    public LookupModel PaymentMethod { get; set; }
}
