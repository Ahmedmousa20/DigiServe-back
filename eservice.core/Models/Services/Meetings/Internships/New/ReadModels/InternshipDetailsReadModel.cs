using core.Models.Services.Meetings.New.ReadModels;

namespace core.Models.Services.Meetings.Internships.New.ReadModels;

public sealed class InternshipDetailsReadModel : MeetingRequestDetailsReadModel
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
