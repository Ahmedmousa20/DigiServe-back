namespace core.Models.Services.Meetings.Internships.Modification.WriteModels;

public sealed class UpdateInternshipModificationRequest : IModelMarker
{
    public string? NameAr { get; init; }
    public string? NameEn { get; init; }
    public string? ShortName { get; init; }

    public TimeOnly? IssueAppointment { get; init; }
    public TimeOnly? DueAppointment { get; init; }

    public DateTime? IssueDateGregorian { get; init; }
    public DateTime? DueDateGregorian { get; init; }

    public string? IssueDateHijri { get; init; }
    public string? DueDateHijri { get; init; }
}
