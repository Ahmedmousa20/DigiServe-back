using Core.Entities;

namespace core.Models.Admin.Lookup;

public class LookupModel : TransactionEntityBaseWithoutReleations
{
    public string? LookupAr { get; set; }
    public string? LookupEn { get; set; }
    public bool IsActive { get; set; }
    public int FkLookupTypeId { get; set; }
}
