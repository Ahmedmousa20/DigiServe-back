using Core.Entities;

namespace core.Models.Admin.Lookup;

public class LookupTypeModel : TransactionEntityBaseWithoutReleations, IModelMarker
{
    public string? TypeAr { get; set; }
    public string? TypeEn { get; set; }
    public bool IsActive { get; set; }
}
