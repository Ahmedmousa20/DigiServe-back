namespace core.Models.Accounts.Profiles;

public sealed class TrainingCenterMainData
{
    public string? TrainingCenterUnionNumber { get; set; }
    public string? TrainingCenterActivityCommercialType { get; set; }
    public string? TrainingCenterActivityCommercialTypeAr { get; set; }
    public string? TrainingCenterSourceCommercialName { get; set; }
    public string? TrainingCenterName { get; set; }
    public string? TrainingCenterNameAr { get; set; }
    public DateTime? TrainingCenterStartLicanceDate { get; set; }
    public DateTime? TrainingCenterAnnualConfirmationDate { get; set; }
    public string? TrainingCenterPhoneNumber { get; set; }
    public string? TrainingCenterType { get; set; }
    public string? TrainingCentereTypeAr { get; set; }
    public string? TrainingCenterOwnerName { get; set; }
    public string? TrainingCenterSSN { get; set; }
    public string? TrainingCenterPublicName { get; set; }
    public string? TrainingCenterLicanceCountryNumber { get; set; }
    public string? TrainingCenterWebsiteUrl { get; set; }
    public string? TrainingCenterEmail { get; set; }
    public bool TrainingCenterIsEmailVerified { get; set; }
    public bool TrainingCenterRulesAcceptance { get; set; }

    /// <summary>
    /// رقم الترخيص  الجمعيه.
    /// </summary>
    public string LicenseNumber { get; set; } = null!;

    /// <summary>
    ///  ترخيص الجمعية او قرار انشاء الجمعية.
    /// </summary>
    public string LicenseAttachmentDocId { get; set; } = null!;
}
