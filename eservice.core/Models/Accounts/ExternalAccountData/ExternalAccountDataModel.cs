namespace core.Models.Accounts.ExternalAccountData;

// One row per external user; Id is the UserProfile id.
public class ExternalAccountDataModel
{
    public int Id { get; set; }
    public string FkUserId { get; set; }
    public string? UserName { get; set; }
    public string NationalId { get; set; }
    public string FullNameAr { get; set; }
    public string? FullNameEn { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public int? NationalityId { get; set; }
    public string? NationalityAr { get; set; }
    public string? NationalityEn { get; set; }
    public bool IsPhoneVerified { get; set; }
    public bool IsEmailVerified { get; set; }

    /// <summary>
    /// Commercial register numbers of the user's company linked accounts.
    /// </summary>
    public List<string> CommercialRecords { get; set; } = [];

    /// <summary>
    /// Registration request numbers of the user's linked accounts.
    /// </summary>
    public List<string> RequestNumbers { get; set; } = [];
}
