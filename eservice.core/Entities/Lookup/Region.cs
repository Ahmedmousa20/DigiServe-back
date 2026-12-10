using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities.Admin.Lookup;

[Table("Region", Schema = "Lookup")]
public class Region : TransactionEntityBase
{
    [StringLength(250)]
    public string Name { get; set; }
    public string NameAr { get; set; }
    public bool IsActive { get; set; } = true;
    public int FkCountryId { get; set; }
    public int? Latitude { get; set; }
    public int? Longitude { get; set; }

    [ForeignKey("FkRegionId")]
    public ICollection<City> Cities { get; set; }
}
