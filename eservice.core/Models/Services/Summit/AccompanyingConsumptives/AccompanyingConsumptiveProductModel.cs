using core.Models.Admin.Lookup;

namespace core.Models.Services.Summit.AccompanyingConsumptives;

public class AccompanyingConsumptiveProductModel
{
    public int FkProductType { get; set; }
    public int? FKAccompanyingConsumptiveId { get; set; }
    public LookupModel ProductType { get; set; }
}
