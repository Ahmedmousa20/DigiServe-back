namespace core.Models.Accounts.ExternalAccountData;

public class UpdateExternalAccountDataModel
{
    /// <summary>
    /// The UserProfile id of the external user being updated.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Login username, independent of the national ID.
    /// </summary>
    public string UserName { get; set; } = string.Empty;
    public string NationalId { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }
    public string FullNameAr { get; set; }
    public string? FullNameEn { get; set; }
    public int NationalityId { get; set; }

    /// <summary>
    /// File-server id of the document that justifies the change.
    /// </summary>
    public string AttachmentDocId { get; set; }
}
