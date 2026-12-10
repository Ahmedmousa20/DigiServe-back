using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("Status", Schema = "Lookup")]
public class Status : NotIdentityTransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Name { get; set; }

    [StringLength(250)]
    [Required]
    public string NameAr { get; set; }

    public bool IsActive { get; set; }
}
