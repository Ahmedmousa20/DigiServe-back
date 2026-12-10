using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace core.Entities.EconomicClassification;

[Table("CalssificationGroup", Schema = "EconomicClassification")]
public class ClassificationGroup : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Name { get; set; }
    public bool IsActive { get; set; }

    [StringLength(250)]
    [Required]
    public string NameAr { get; set; }

    [ForeignKey(nameof(EconomicSection))]
    public int SectionId { get; set; }

    public EconomicSection EconomicSection { get; set; }
    public ICollection<Category> Categories { get; set; } = new List<Category>();
}
