using core.Models.Services.Meetings.Modification.WriteModels;

namespace core.Models.Services.Meetings.Workshops.Modification.WriteModels;

public sealed class WorkshopRequestModificationDateModel : MeetingRequestModificationDateModel
{
    public DateTime? DueDateGregorian { get; set; }
    public string? DueDateHijri { get; set; }
}
