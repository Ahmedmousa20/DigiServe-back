namespace core.Models.Services.Meetings.New.WriteModels.Internal;

public sealed class UpdateInternalMeetingRequestDateModel
{
    public TimeOnly IssueAppointment { get; set; }
    public TimeOnly DueAppointment { get; set; }
    public DateTime IssueDateGregorian { get; set; }
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    public string IssueDateHijri { get; set; }

    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public string DueDateHijri { get; set; }
};
