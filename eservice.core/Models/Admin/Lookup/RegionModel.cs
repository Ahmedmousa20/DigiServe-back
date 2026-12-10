using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class RegionModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(250)]
    public string Name { get; set; }
    public string NameAr { get; set; }
    public bool IsActive { get; set; } = true;
    public int? FkCountryId { get; set; }
    public int? Latitude { get; set; }
    public int? Longitude { get; set; }
}
