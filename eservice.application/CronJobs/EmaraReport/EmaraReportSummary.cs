using System.Globalization;

namespace services.CronJobs.EmaraReport;

/// <summary>
/// What the Emara report test API returns: the window, email and file details, and every row exactly as it is
/// written to the Excel sheet, so a tester can compare the JSON, the downloaded sheet and the emailed one.
/// </summary>
public sealed record EmaraReportSummary(
    string ReportDate,
    string WindowFromSaudiTime,
    string WindowToSaudiTime,
    string Subject,
    string FileName,
    string[] Recipients,
    int EventsCount,
    bool? EmailSent,
    IReadOnlyList<EmaraReportSummaryRow> Rows
)
{
    private const string DateTimeFormat = "yyyy-MM-dd HH:mm";

    public static EmaraReportSummary From(EmaraReportFile report, string[] recipients, bool? emailSent = null) =>
        new(
            report.Window.ReportDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            report.Window.FromLocal.ToString(DateTimeFormat, CultureInfo.InvariantCulture),
            report.Window.ToLocal.ToString(DateTimeFormat, CultureInfo.InvariantCulture),
            report.Subject,
            report.FileName,
            recipients,
            report.Rows.Count,
            emailSent,
            report.Rows.Select(EmaraReportSummaryRow.From).ToList()
        );
}

/// <summary>
/// One sheet row, columns in sheet order, values formatted as in the sheet.
/// </summary>
public sealed record EmaraReportSummaryRow(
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
    string? StartTime,
    string? EndTime
)
{
    public static EmaraReportSummaryRow From(EmaraReportRow row) =>
        new(
            row.ApplicationNumber,
            row.EventName,
            row.OrganizerName,
            row.VenueName,
            row.Region,
            row.City,
            row.OrganizerMobile,
            row.StartDateHijri,
            row.EndDateHijri,
            row.LocalParticipants,
            EmaraReportExcelBuilder.FormatTime(row.StartTime),
            EmaraReportExcelBuilder.FormatTime(row.EndTime)
        );
}
