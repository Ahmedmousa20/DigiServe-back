namespace core.Models.Orders;

public class RegisterLinkedAccountModel
{
    public int StatusId { get; set; }
    public int? EntityTypeId { get; set; }
    public int? SubTypeId { get; set; }
    public string UnionNumber { get; set; }
    public string? Name { get; set; }
    public string? NameAr { get; set; }
    public string RegionName { get; set; }
    public string EmailVerificationCode { get; set; }
    public string PhoneNumber { get; set; }
    public string OwnerName { get; set; }
    public string PublicName { get; set; }
    public string LicanceCountryNumber { get; set; }
    public string BuildingNumber { get; set; }
    public string PostNumber { get; set; }
    public string Street { get; set; }
    public string? AdditionalNumber { get; set; }
    public string WebsiteUrl { get; set; }
    public bool RulesAcceptance { get; set; }
    public DateTime AnnualConfirmationDate { get; set; }
}
