namespace core.Models.Accounts.Profiles;
public class CharitableOrganizationMainData
{
    public string? CharitableOrganizationUnionNumber { get; set; }
    public string? CharitableOrganizationActivityCommercialType { get; set; }
    public string? CharitableOrganizationActivityCommercialTypeAr { get; set; }
    public string? CharitableOrganizationSourceCommercialName { get; set; }
    public string? CharitableOrganizationName { get; set; }
    public string? CharitableOrganizationNameAr { get; set; }
    public DateTime? CharitableOrganizationStartLicanceDate { get; set; }
    public DateTime? CharitableOrganizationAnnualConfirmationDate { get; set; }
    public string? CharitableOrganizationPhoneNumber { get; set; }
    public string? CharitableOrganizationType { get; set; }
    public string? CharitableOrganizationTypeAr { get; set; }
    public string? CharitableOrganizationOwnerName { get; set; }
    public string? CharitableOrganizationSSN { get; set; }
    public string? CharitableOrganizationPublicName { get; set; }
    public string? CharitableOrganizationLicanceCountryNumber { get; set; }
    public string? CharitableOrganizationWebsiteUrl { get; set; }
    public string? CharitableOrganizationEmail { get; set; }
    public bool CharitableOrganizationIsEmailVerified { get; set; }
    public bool CharitableOrganizationRulesAcceptance { get; set; }

    /// <summary>
    /// رقم الترخيص  الجمعيه.
    /// </summary>
    public string LicenseNumber { get; set; } = null!;

    /// <summary>
    ///  ترخيص الجمعية او قرار انشاء الجمعية.
    /// </summary>
    public string LicenseAttachmentDocId { get; set; } = null!;
}
