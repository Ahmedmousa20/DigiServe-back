using core.Models.Admin.Master;

namespace core.Models.Payments;

public sealed record ReadServicePriceModel : WriteServicePriceModel
{
    public ServiceModel Service { get; set; }
}
