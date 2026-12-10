using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Lookup;

[Table("LookupType", Schema = "Lookup")]
public class LookupType : TransactionEntityBase
{
    public string? TypeAr { get; set; }
    public string? TypeEn { get; set; }
    public bool IsActive { get; set; }
    public virtual ICollection<LookUp> Lookups { get; set; } = new HashSet<LookUp>();
}
