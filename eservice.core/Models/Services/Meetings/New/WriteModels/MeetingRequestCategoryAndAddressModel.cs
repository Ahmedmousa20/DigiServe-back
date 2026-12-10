using core.Models.Services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.New.WriteModels;

// التصنيف والعنوان
public record MeetingRequestCategoryAndAddressModel
{
    public int? FKEconomicSectionId { get; set; }
    public int? FKGroupId { get; set; }
    public int? FKCategoryId { get; set; }
    public int? FKActiveParticipantId { get; set; }
    public string? ActiveParticipantName { get; set; }
    public string Description { get; set; }
    public int? LocalAttendeesNumber { get; set; }
    public int? InternationalAttendeesNumber { get; set; }
    public DateTime? IssueDateGregorian { get; set; }
    public DateTime? DueDateGregorian { get; set; }
    public string? IssueDateHijri { get; set; }
    public string? DueDateHijri { get; set; }
    public TimeOnly? IssueAppointment { get; set; }
    public TimeOnly? DueAppointment { get; set; }

    public List<MeetingMediaCoverageLevelModel>? MeetingMediaCoverageLevels { get; set; }
    public int? FKParticipantTypeId { get; set; }

    public MeetingRequestCategoryAndAddressModel()
    {
        FKEconomicSectionId = 0;
        FKGroupId = 0;
        FKCategoryId = 0;
        FKActiveParticipantId = null;
        ActiveParticipantName = null;
        Description = string.Empty;
        LocalAttendeesNumber = 0;
        InternationalAttendeesNumber = 0;
        IssueDateGregorian = DateTime.UtcNow;
        DueDateGregorian = DateTime.UtcNow;
        IssueAppointment = TimeOnly.MinValue;
        DueAppointment = TimeOnly.MinValue;
        MeetingMediaCoverageLevels = new List<MeetingMediaCoverageLevelModel>();
        FKParticipantTypeId = 0;
    }

    public MeetingRequestCategoryAndAddressModel(
        int fkEconomicSectionId,
        int fkGroupId,
        int fkCategoryId,
        int? fkActiveParticipantId,
        string? activeParticipantName,
        string description,
        int localAttendeesNumber,
        int internationalAttendeesNumber,
        DateTime issueDateGregorian,
        DateTime dueDateGregorian,
        TimeOnly issueAppointment,
        TimeOnly dueAppointment,
        List<MeetingMediaCoverageLevelModel> levelOfMmediaCoverageIds,
        int fkParticipantTypeId
    )
    {
        FKEconomicSectionId = fkEconomicSectionId;
        FKGroupId = fkGroupId;
        FKCategoryId = fkCategoryId;
        FKActiveParticipantId = fkActiveParticipantId;
        ActiveParticipantName = activeParticipantName;
        Description = description;
        LocalAttendeesNumber = localAttendeesNumber;
        InternationalAttendeesNumber = internationalAttendeesNumber;
        IssueDateGregorian = issueDateGregorian;
        DueDateGregorian = dueDateGregorian;
        MeetingMediaCoverageLevels = levelOfMmediaCoverageIds ?? new List<MeetingMediaCoverageLevelModel>();
        FKParticipantTypeId = fkParticipantTypeId;
        DueAppointment = dueAppointment;
        IssueAppointment = issueAppointment;
    }
}
