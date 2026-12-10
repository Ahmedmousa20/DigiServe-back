using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.EconomicClassification;

[Table(nameof(Category), Schema = nameof(EconomicClassification))]
public class Category : TransactionEntityBase
{
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsActive { get; set; }

    [ForeignKey(nameof(ClassificationGroup))]
    public int FKClassificationGroupId { get; set; }

    public ClassificationGroup ClassificationGroup { get; set; }
}
