using Core.FilterParamsModels;

namespace core.FilterParamsModels.Login;

public class PrivilegeFilterParams : BaseFilterParams
{
    public int? UserProfileId { get; set; }
    public bool? ElectronicServices { get; set; }
    public bool? Events { get; set; }
    public bool? MediaCenter { get; set; }
    public bool? Recruitment { get; set; }
    public bool? UsagePolicy { get; set; }
    public bool? SupportCenter { get; set; }
    public bool? MailSubscriptions { get; set; }
    public bool? Promotion { get; set; }
    public bool? Settings { get; set; }

    public override string Schema => "Login";
}
