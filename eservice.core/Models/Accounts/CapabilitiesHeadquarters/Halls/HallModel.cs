using Core.Models;

namespace core.Models.Accounts.CapabilitiesHeadquarters.Halls;

public sealed class HallModel : TransactionEntityBaseModel
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public int Capacity { get; set; }
    public double TotalArea { get; set; }
    public double RegisterArea { get; set; }
    public double PriceForRentPerDay { get; set; }
    public bool IsPriceIncludesProvidedServices { get; set; }
}
