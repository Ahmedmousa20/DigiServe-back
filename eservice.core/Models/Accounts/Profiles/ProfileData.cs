using core.Models.Orders;

namespace core.Models.Accounts.Profiles;

public sealed class ProfileData
{
    public int? Id { get; set; }
    public string RequestNumber { get; set; }
    public string? RequestId { get; set; }

    public int EntityTypeId { get; set; }

    /// <summary>
    /// account template ar doc id
    /// </summary>
    public string? ArDocId { get; set; }

    /// <summary>
    /// account template en doc id
    /// </summary>
    public string? EnDocId { get; set; }

    public HeaderData HeaderData { get; set; }

    public CompanyMainData? CompanyMainData { get; set; }

    public SpeakerMainData? SpeakerMainData { get; set; }

    public CapabilitiesHeadquarterMainData? CapabilitiesHeadquarterMainData { get; set; }

    public AddressData? AddressData { get; set; }
    public InvoiceData? InvoiceData { get; set; }
    public GovernmentalMainData? GovernmentMainData { get; set; }
    public ProfessionalScientificHealthAssociationMainData? ProfessionalScientificHealthAssociationMainData { get; set; }
    public CharitableOrganizationMainData? CharitableOrganizationMainData { get; set; }
    public TrainingCenterMainData? TrainingCenterMainData { get; set; }
    public List<AvailableServiceData> AvailableServices { get; set; } = new();

    public List<SpeakerPastEventData>? SpeakerPastEvents { get; set; }

    public LinkedAccountModel? linkedAccount { get; set; }
}
