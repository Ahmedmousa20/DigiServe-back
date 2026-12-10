using System.ComponentModel.DataAnnotations;
using Core.Entities;

namespace Core.Models.Setting;

public class EnumValueModel : TransactionEntityBaseWithoutReleations
{
    [StringLength(250)]
    [Required]
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public bool? IsActive { get; set; }
    public int? FkEnumMainId { get; set; }
    public string? Email { get; set; }
}
