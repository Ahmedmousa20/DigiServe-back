using Core.Entities;

namespace core.Models.Setting;

public class LinksModel : TransactionEntityBaseWithoutReleations
{
    public string? SnapChatLink { get; set; }
    public bool? SnapChatLinkActivation { get; set; }
    public string? LinkedInLink { get; set; }
    public bool? LinkedInActivation { get; set; }
    public string? SiteLink { get; set; }
    public bool? SiteActivation { get; set; }
}
