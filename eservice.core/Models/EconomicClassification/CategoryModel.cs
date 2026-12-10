using Core.Entities;

namespace core.Models.EconomicClassification;

public class CategoryModel : TransactionEntityBase, IModelMarker
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }
    public int fKClassificationGroupId { get; set; }
}
