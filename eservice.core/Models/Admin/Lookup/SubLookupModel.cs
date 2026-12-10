using Core.Entities;

namespace core.Models.Admin.Lookup;

public class SubLookupModel : TransactionEntityBaseWithoutReleations
{
    public string? SubLookupAr { get; set; }
    public string? SubLookupEn { get; set; }
    public bool? IsActive { get; set; }
    public int FkLookupId { get; set; }
}
