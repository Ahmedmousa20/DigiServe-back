namespace core.Models.services.Meetings.New.WriteModels;

// بيانات مالك الفعالية
public record MeetingRequestOwnerDataModel
{
    public bool? IsGovernmentAgency { get; init; }
    public bool? InsideTheKingdom { get; init; }
    public string? UnifiedNumber { get; init; }
    public string? AttachmentUrl { get; init; }
    public int? FKEventManagerId { get; init; }
    public string? OwnerName { get; init; }
    public string? CommercialActivityName { get; init; }
    public string? OfficialAssigneeName { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }

    public MeetingRequestOwnerDataModel(
        bool isGovernmentAgency,
        bool insideTheKingdom,
        string unifiedNumber,
        string attachmentUrl,
        int fkEventManagerId,
        string ownerName,
        string commercialActivityName,
        string officialAssigneeName,
        string email,
        string phoneNumber
    )
    {
        IsGovernmentAgency = isGovernmentAgency;
        InsideTheKingdom = insideTheKingdom;
        UnifiedNumber = unifiedNumber;
        AttachmentUrl = attachmentUrl;
        FKEventManagerId = fkEventManagerId;
        OwnerName = ownerName;
        CommercialActivityName = commercialActivityName;
        OfficialAssigneeName = officialAssigneeName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public MeetingRequestOwnerDataModel() { }
}
