namespace core.Models.Accounts.Profiles;

public sealed class ProfessionalScientificHealthAssociationMainData
{
    public string? ProfessionalScientificHealthAssociationUnionNumber { get; set; }
    public string? ProfessionalScientificHealthAssociationActivityCommercialType { get; set; }
    public string? ProfessionalScientificHealthAssociationActivityCommercialTypeAr { get; set; }
    public string? ProfessionalScientificHealthAssociationSourceCommercialName { get; set; }
    public string? ProfessionalScientificHealthAssociationName { get; set; }
    public string? ProfessionalScientificHealthAssociationNameAr { get; set; }
    public DateTime? ProfessionalScientificHealthAssociationStartLicanceDate { get; set; }
    public DateTime? ProfessionalScientificHealthAssociationAnnualConfirmationDate { get; set; }
    public string? ProfessionalScientificHealthAssociationPhoneNumber { get; set; }
    public string? ProfessionalScientificHealthAssociationType { get; set; }
    public string? ProfessionalScientificHealthAssociationeTypeAr { get; set; }
    public string? ProfessionalScientificHealthAssociationOwnerName { get; set; }
    public string? ProfessionalScientificHealthAssociationSSN { get; set; }
    public string? ProfessionalScientificHealthAssociationPublicName { get; set; }
    public string? ProfessionalScientificHealthAssociationLicanceCountryNumber { get; set; }
    public string? ProfessionalScientificHealthAssociationWebsiteUrl { get; set; }
    public string? ProfessionalScientificHealthAssociationEmail { get; set; }
    public bool ProfessionalScientificHealthAssociationIsEmailVerified { get; set; }
    public bool ProfessionalScientificHealthAssociationRulesAcceptance { get; set; }

    /// <summary>
    /// رقم الترخيص  الجمعيه.
    /// </summary>
    public string LicenseNumber { get; set; } = null!;

    /// <summary>
    ///  ترخيص الجمعية او قرار انشاء الجمعية.
    /// </summary>
    public string LicenseAttachmentDocId { get; set; } = null!;
}
