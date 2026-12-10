using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("Nationality", Schema = "Lookup")]
public class Nationality : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Name { get; set; }
    public string NameAr { get; set; }
    public bool IsActive { get; set; }
}
