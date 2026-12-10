namespace core.Models.Accounts.Profiles;

public sealed class CompanyMainData
{
    public string? CompanyUnionNumber { get; set; }
    public string? CompanyActivityCommercialType { get; set; }
    public string? CompanyActivityCommercialTypeAr { get; set; }
    public string? CompanySourceCommercialName { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyNameAr { get; set; }
    public string? CompanyLicanceStatus { get; set; }
    public string? CompanyLicanceStatusAr { get; set; }
    public DateTime? CompanyStartLicanceDate { get; set; }
    public DateTime? CompanyAnnualConfirmationDate { get; set; }
    public string? CompanyPhoneNumber { get; set; }
    public string? CompanyCompanyType { get; set; }
    public string? CompanyCompanyTypeAr { get; set; }
    public string? CompanyOwnerName { get; set; }
    public string? CompanySSN { get; set; }
    public string? CompanyPublicName { get; set; }
    public string? CompanyLicanceCountryNumber { get; set; }
    public string? CompanyWebsiteUrl { get; set; }
    public string? CompanyEmail { get; set; }
    public bool CompanyIsEmailVerified { get; set; }
    public bool CompanyRulesAcceptance { get; set; }
}
