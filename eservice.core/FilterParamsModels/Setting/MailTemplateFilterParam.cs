using Core.FilterParamsModels;

namespace core.FilterParamsModels.Setting;

public class MailTemplateFilterParam : BaseFilterParams
{
    public string? Address { get; set; }
    public string? AddressAr { get; set; }

    public int? FkMessageTypeId { get; set; }
    public bool? IsActive { get; set; }

    public override string Schema => "Setting";
}
