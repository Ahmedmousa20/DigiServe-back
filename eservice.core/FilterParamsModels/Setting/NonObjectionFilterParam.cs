using Core.FilterParamsModels;

namespace core.FilterParamsModels.Setting;

public class NonObjectionFilterParam : BaseFilterParams
{
    public string NameEn { get; set; }
    public string NameAr { get; set; }
    public int? FkCategoryEntityId { get; set; }
    public string Email { get; set; }
    public bool? IsActive { get; set; }
    public override string Schema => "Setting";
}
