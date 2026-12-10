namespace core.Models.Services.Meetings.Modification.WriteModels;

public class MeetingRequestModificationDateModel : IModelMarker
{
    public DateTime? IssueDateGregorian { get; set; }
    public string? IssueDateHijri { get; set; }
    public TimeOnly? IssueAppointment { get; set; }
    public TimeOnly? DueAppointment { get; set; }
}
