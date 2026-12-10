using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities;

namespace core.Entities.Setting.Links;

[Table("SocialMediaLinks", Schema = "Setting")]
public class SocialMediaLinks : TransactionEntityBase
{
    public string? SnapChatLink { get; set; }
    public bool? SnapChatLinkActivation { get; set; }
    public string? LinkedInLink { get; set; }
    public bool? LinkedInActivation { get; set; }
    public string? SiteLink { get; set; }
    public bool? SiteActivation { get; set; }
}
