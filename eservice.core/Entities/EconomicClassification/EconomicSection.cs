using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.EconomicClassification;

[Table("EconomicSections", Schema = "EconomicClassification")]
public class EconomicSection : TransactionEntityBase
{
    public string NameAr { get; set; } = null!;
    public string NameEn { get; set; } = null!;
    public string? Terms { get; set; }
    public bool IsActive { get; set; }

    public ICollection<ClassificationGroup> Groups { get; set; } = new List<ClassificationGroup>();
}
