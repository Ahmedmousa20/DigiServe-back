namespace core.Models.Services.Meetings.New.WriteModels.Internal;

public sealed class UpdateLectureDateModel
{
    public TimeOnly IssueAppointment { get; set; }
    public TimeOnly DueAppointment { get; set; }

    public DateTime IssueDateGregorian { get; set; }
    public string issueDateHijri { get; set; }
};
