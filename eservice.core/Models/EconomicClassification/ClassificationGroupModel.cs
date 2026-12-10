using Core.Entities;

namespace core.Models.EconomicClassification;

public class ClassificationGroupModel : TransactionEntityBase, IModelMarker
{
    public string NameAr { get; set; } = null!;
    public string Name { get; set; } = null!;
    public bool IsActive { get; set; }
    public int SectionId { get; set; }
}
