namespace core.Models.Accounts.Profiles;

public sealed class GovernmentalMainData
{
    public string OrganizationCategory { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string FaxCode { get; set; } = null!;
    public string BuildingNumber { get; set; } = null!;
    public string MailboxCode { get; set; } = null!;
    public string Destrict { get; set; } = null!;
    public string Street { get; set; } = null!;
    public string City { get; set; } = null!;
    public string SubNumber { get; set; } = null!;
    public string ShortAddress { get; set; } = null!;
    public string? WebsiteUrl { get; set; }
    public string Email { get; set; } = null!;
    public string? AuthorizationLetterAttachmentDocId { get; set; }
}
