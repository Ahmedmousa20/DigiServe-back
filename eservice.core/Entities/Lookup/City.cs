using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("City", Schema = "Lookup")]
public class City : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Name { get; set; }
    public string NameAr { get; set; }
    public bool IsActive { get; set; }
    public int FkRegionId { get; set; }
    public int FkCountryId { get; set; }
}
