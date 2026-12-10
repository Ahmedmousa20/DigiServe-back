using core.Models.Services.Meetings.Modification.WriteModels;

namespace core.Models.Services.Meetings.Gatherings.Modification.WriteModels;

public sealed class GatheringRequestModificationDateModel : MeetingRequestModificationDateModel
{
    public DateTime? DueDateGregorian { get; set; }
    public string? DueDateHijri { get; set; }
}
