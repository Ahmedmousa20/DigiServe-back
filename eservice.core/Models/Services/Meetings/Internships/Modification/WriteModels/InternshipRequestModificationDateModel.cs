using core.Models.Services.Meetings.Modification.WriteModels;

namespace core.Models.Services.Meetings.Internships.Modification.WriteModels;

public sealed class InternshipRequestModificationDateModel : MeetingRequestModificationDateModel
{
    public DateTime? DueDateGregorian { get; set; }
    public string? DueDateHijri { get; set; }
}
