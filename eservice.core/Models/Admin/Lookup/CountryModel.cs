using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Admin.Lookup;

public class CountryModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(250)]
    public string Name { get; set; }
    public string NameAr { get; set; }
    public bool IsActive { get; set; }
    public ICollection<RegionModel> Regions { get; set; }
    public string? CountryKey { get; set; }
}
