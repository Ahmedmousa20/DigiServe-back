namespace services.CronJobs.EmaraReport;

/// <summary>
/// Builds and sends the Emara report. Shared by the daily <see cref="EmaraReportJob"/> and the test API, so both
/// produce exactly the same sheet and email.
/// </summary>
public interface IEmaraReportService
{
    /// <summary>
    /// The <c>EmaraReport</c> section of appsettings, validated.
    /// </summary>
    EmaraReportOptions Options { get; }

    /// <summary>
    /// Queries the events licensed in <paramref name="window"/> and builds the Excel sheet.
    /// </summary>
    Task<EmaraReportFile> BuildAsync(EmaraReportWindow window, CancellationToken cancellationToken = default);

    /// <summary>
    /// Emails <paramref name="report"/> to <see cref="EmaraReportOptions.Recipients"/>, with the sheet attached only when it has events.
    /// Returns false when the email service could not send it.
    /// </summary>
    Task<bool> SendAsync(EmaraReportFile report);
}

/// <summary>
/// One built Emara report: the window it covers, its rows, and the email subject and Excel file made from them.
/// </summary>
public sealed record EmaraReportFile(
    EmaraReportWindow Window,
    IReadOnlyList<EmaraReportRow> Rows,
    string Subject,
    string FileName,
    byte[] Content
);
