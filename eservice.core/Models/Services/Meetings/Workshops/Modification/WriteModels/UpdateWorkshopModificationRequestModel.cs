
namespace core.Models.Services.Meetings.Workshops.Modification.WriteModels;
public sealed class UpdateWorkshopModificationRequest : IModelMarker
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
