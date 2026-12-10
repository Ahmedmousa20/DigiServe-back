namespace core.Models.Orders;

/// <summary>
/// Row of the admin linked accounts list (replaces the Accounts_LinkedAccount_GetAllLinkedAccount stored procedure result).
/// </summary>
public class AdminLinkedAccount : IModelMarker
{
    public int Id { get; set; }
    public int AccountNumber { get; set; }
    public string RequestNumber { get; set; }
    public string RequestId { get; set; }

    public string ManagerPhone { get; set; }
    public string ManagerNameEn { get; set; }
    public string ManagerNameAr { get; set; }
    public string ManagerEmail { get; set; }
    public int? ManagerId { get; set; }
    public bool IsPhoneNumberVerified { get; set; }

    public int EntityTypeId { get; set; }
    public string EntityTypeNameEn { get; set; }
    public string EntityTypeNameAr { get; set; }

    public bool IsActive { get; set; }
    public int StatusId { get; set; }
    public string StatusNameEn { get; set; }
    public string StatusNameAr { get; set; }

    public int? CompanyId { get; set; }
    public DateTime? CompanyAnnualConfirmationDate { get; set; }
    public string? CompanyCommercialRecord { get; set; }
    public string? CompanyActivityCommercialType { get; set; }
    public string? CompanySourceCommercialName { get; set; }
    public string? CompanyNameEn { get; set; }
    public string? CompanyNameAr { get; set; }
    public string? CompanySSN { get; set; }

    public string? GovernmentOrganizationName { get; set; }
    public string? SpeakerNameAr { get; set; }
    public string? SpeakerNameEn { get; set; }
    public string? HostingVenueNameAr { get; set; }
    public string? HostingVenueNameEn { get; set; }
    public string? ProfessionalScientificHealthAssociationName { get; set; }
    public string? CharitableOrganizationName { get; set; }
    public string? TrainingCenterName { get; set; }

    public DateTime CreationDate { get; set; }
}
