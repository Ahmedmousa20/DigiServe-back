using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("Country", Schema = "Lookup")]
public class Country : TransactionEntityBase
{
    [StringLength(250)]
    [Required]
    public string Name { get; set; }
    public string NameAr { get; set; }

    public bool IsActive { get; set; }

    [ForeignKey("FkCountryId")]
    public ICollection<Region> Regions { get; set; }

    [ForeignKey("FkCountryId")]
    public ICollection<City> Cities { get; set; }

    [StringLength(250)]
    public string? CountryKey { get; set; }
}
