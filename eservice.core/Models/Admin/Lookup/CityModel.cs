using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class CityModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(250)]
    [Required]
    public string Name { get; set; }
    public string NameAr { get; set; }
    public bool IsActive { get; set; }
    public int FkRegionId { get; set; }
    public int FkCountryId { get; set; } = 1;
}
