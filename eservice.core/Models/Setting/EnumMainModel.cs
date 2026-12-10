using Core.Entities;

namespace Core.Models.Setting;

public class EnumMainModel : TransactionEntityBaseWithoutReleations
{
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public bool? IsActive { get; set; }
    public string? Note { get; set; }
    public ICollection<EnumValueModel>? EnumValues { get; set; }
}
