
using Core.Models;

namespace core.Models.EconomicClassification;

public class EconomicSectionModel : TransactionEntityBaseModel, IModelMarker
{
    public string NameAr { get; set; } = null!;
    public string NameEn { get; set; } = null!;
    public string? Terms { get; set; }
    public bool IsActive { get; set; }
}
