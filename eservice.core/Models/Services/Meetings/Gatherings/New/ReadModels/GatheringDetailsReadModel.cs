using core.Models.Services.Meetings.New.ReadModels;

namespace core.Models.Services.Meetings.Gatherings.New.ReadModels;

public sealed class GatheringDetailsReadModel : MeetingRequestDetailsReadModel
{
    /// <summary>
    ///  تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }
}
