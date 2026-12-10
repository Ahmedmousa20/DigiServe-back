using core.Models.Services.Meetings.Modification.ReadModels;

namespace core.Models.Services.Meetings.Internships.Modification.ReadModels;

public sealed class InternshipModificationDetailsReadModel : MeetingModificationDetailsReadModel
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
