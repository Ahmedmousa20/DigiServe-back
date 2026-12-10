using Core.Entities;

namespace core.Models.Setting;

public class NonObjectionModel : TransactionEntityBaseWithoutReleations
{
    public string NameEn { get; set; }
    public string NameAr { get; set; }
    public int? FkCategoryEntityId { get; set; }
    public string Email { get; set; }
    public bool? IsActive { get; set; }
    public string EnumValueEn { get; set; }
    public string EnumValueAr { get; set; }
}
