using core.Models.Admin.Lookup;

namespace core.Models.Services.Exhibition.Consumptives.New;

public class ConsumptiveProductModel
{
    // <summary>
    /// نوع المنتج
    /// </summary>
    public int? FkProductType { get; set; }
    public int? FKConsumptiveId { get; set; }
    public LookupModel ProductType { get; set; }
}
