namespace core.Models.Services.Meetings.Modification.EditModels;

public record MeetingRequestModificationEfficacyDataModel
{
    /// <summary>
    ///  الموعد من
    /// </summary>
    public DateTime IssueAppointment { get; set; }

    /// <summary>
    ///  الموعد الي
    /// </summary>
    public DateTime DueAppointment { get; set; }

    /// <summary>
    /// تاريخ النهاية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    /// تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDateGregorian { get; set; }

    public MeetingRequestModificationEfficacyDataModel(
        DateTime issueAppointment,
        DateTime dueAppointment,
        DateTime dueDateGregorian,
        DateTime issueDateGregorian
    )
    {
        IssueAppointment = issueAppointment;
        DueAppointment = dueAppointment;
        DueDateGregorian = dueDateGregorian;
        IssueDateGregorian = issueDateGregorian;
    }
}
