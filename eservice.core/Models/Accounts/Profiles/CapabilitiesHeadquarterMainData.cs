namespace core.Models.Accounts.Profiles;

public sealed class CapabilitiesHeadquarterMainData
{
    public string? CapabilitiesHeadquarterUnionNumber { get; set; }
    public string? CapabilitiesHeadquarterNameAr { get; set; }
    public string? CapabilitiesHeadquarterNameEn { get; set; }
    public string? CapabilitiesHeadquarterCommercialActivityType { get; set; }
    public string? CapabilitiesHeadquarterSourceOfCommercialLicense { get; set; }
    public string? CapabilitiesHeadquarterCEONameAr { get; set; }
    public string? CapabilitiesHeadquarterCEONameEn { get; set; }
    public string? CapabilitiesHeadquarterSSN { get; set; }
    public DateTime? CapabilitiesHeadquarterIssueDate { get; set; }
    public DateTime? CapabilitiesHeadquarterDueDate { get; set; }
    public string? CapabilitiesHeadquarterPromotionalName { get; set; }
    public string? CapabilitiesHeadquarterTypeName { get; set; }
    public string? CapabilitiesHeadquarterTypeNameAr { get; set; }
    public string? CapabilitiesHeadquarterCategoryNameAr { get; set; }
    public string? CapabilitiesHeadquarterCategoryName { get; set; }
    public string? CapabilitiesHeadquarterSubCategoryName { get; set; }
    public string? CapabilitiesHeadquarterSubCategoryNameAr { get; set; }
    public double CapabilitiesHeadquarterTotalArea { get; set; }
    public double? CapabilitiesHeadquarterTotalReceptionArea { get; set; }
    public int? CapabilitiesHeadquarterNumberParkingSpaces { get; set; }
    public string? CapabilitiesHeadquarterBioAr { get; set; }
    public string? CapabilitiesHeadquarterBioEn { get; set; }
    public string? CapabilitiesHeadquarterMarketingDocId { get; set; }
    public string? CapabilitiesHeadquarterOwnershipCertificateDocId { get; set; }
    public string? CapabilitiesHeadquarterMyCountryLicenseNumber { get; set; }
    public string? CapabilitiesHeadquarterMyCountryLicenseDocId { get; set; }
    public string? CapabilitiesHeadquarterSafetyLicenseNumber { get; set; }
    public string? CapabilitiesHeadquarterSafetyLicenseDocId { get; set; }
    public string? CapabilitiesHeadquarterTouristLicenseNumber { get; set; }
    public string? CapabilitiesHeadquarterTouristLicenseDocId { get; set; }
    public DateTime? CapabilitiesHeadquarterTourismDueDate { get; set; }
    public double? CapabilitiesHeadquarterTotalRantedArea { get; set; }
    public int? CapabilitiesHeadquarterRoomsCount { get; set; }
    public int? CapabilitiesHeadquarterStarsCount { get; set; }
    public string? CapabilitiesHeadquarterEmail { get; set; }
    public string? CapabilitiesHeadquarterPhone { get; set; }
    public string? CapabilitiesHeadquarterWebsiteUrl { get; set; }
    public string? capabilitiesHeadquarterAccountOwnershipName { get; set; }
    public string? capabilitiesHeadquarterAccountOwnershipNameAr { get; set; }
    public bool CapabilitiesHeadquarterRulesAndConditionsAcceptance { get; set; }

    public List<CapabilitiesHeadquarterHallData> Halls { get; set; }
}
