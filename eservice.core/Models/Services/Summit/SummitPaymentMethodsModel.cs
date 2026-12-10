using Core.Entities;
using core.Models.Admin.Lookup;

namespace core.Models.services.Summit;

public class SummitPaymentMethodsModel : TransactionEntityBaseWithoutReleations
{
    public int? FkPaymentMethod { get; set; }
    public int FkServiceId { get; set; }
    public LookupModel PaymentMethod { get; set; }
}
