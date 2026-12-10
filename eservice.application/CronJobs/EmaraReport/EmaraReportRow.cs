namespace services.CronJobs.EmaraReport;

/// <summary>
/// سطر واحد في تقرير الإمارة - فعالية جديدة صدر ترخيصها خلال فترة التقرير
/// </summary>
public sealed record EmaraReportRow(
    string? ApplicationNumber,
    string? EventName,
    string? OrganizerName,
    string? VenueName,
    string? Region,
    string? City,
    string? OrganizerMobile,
    string? StartDateHijri,
    string? EndDateHijri,
    int? LocalParticipants,
    TimeOnly? StartTime,
    TimeOnly? EndTime
);
