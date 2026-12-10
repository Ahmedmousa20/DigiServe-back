namespace core.Models.Services.Meetings.Gatherings.New.WriteModels;

public class UpdateGatheringDateModel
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
}
