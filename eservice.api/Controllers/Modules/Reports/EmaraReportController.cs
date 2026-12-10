using Core.Exceptions;
using services.CronJobs.EmaraReport;
using Services.Error;

namespace api.Controllers.Modules.Reports;

/// <summary>
/// Test endpoints for the daily Emara report (<see cref="EmaraReportJob"/>): preview the rows, download the sheet, or
/// email it now - built by the same <see cref="IEmaraReportService"/> the job uses, so the output is identical.
/// Not available in Production (404), where "send" would mail the real recipients outside the schedule.
/// </summary>
/// <remarks>
/// <c>date</c> (yyyy-MM-dd, optional) is the day the job runs: the window is the 24 hours ending at the cut-off time on
/// that day, Saudi time - e.g. 2026-11-17 covers 16 Nov 05:00 -> 17 Nov 05:00, what the 05:00 run on the 17th sends.
/// Without it, the last closed window - what the job would send right now. Tomorrow's date gives the window still in
/// progress, so a request approved a minute ago shows up.
/// </remarks>
[ApiController]
[Route("api/emara-report")]
public class EmaraReportController(IEmaraReportService reportService, IHostEnvironment environment) : ControllerBase
{
    /// <summary>
    /// The report as JSON: window, subject, file name, recipients and every row formatted as in the sheet.
    /// </summary>
    [HttpGet("preview")]
    public async Task<IActionResult> PreviewAsync(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken = default
    )
    {
        if (environment.IsProduction())
            return NotFound();

        var report = await reportService.BuildAsync(WindowFor(date), cancellationToken);

        return Ok(
            ApiResponse<EmaraReportSummary>.Success(EmaraReportSummary.From(report, reportService.Options.Recipients))
        );
    }

    /// <summary>
    /// The Excel sheet itself, exactly as it is attached to the email.
    /// </summary>
    [HttpGet("download")]
    public async Task<IActionResult> DownloadAsync(
        [FromQuery] DateOnly? date,
        CancellationToken cancellationToken = default
    )
    {
        if (environment.IsProduction())
            return NotFound();

        var report = await reportService.BuildAsync(WindowFor(date), cancellationToken);

        return File(report.Content, EmaraReportExcelBuilder.ContentType, report.FileName);
    }

    /// <summary>
    /// Builds the report and emails it now to the configured recipients, as the job does at the cut-off time.
    /// </summary>
    [HttpPost("send")]
    public async Task<IActionResult> SendAsync([FromQuery] DateOnly? date, CancellationToken cancellationToken = default)
    {
        if (environment.IsProduction())
            return NotFound();

        var recipients = reportService.Options.Recipients;

        if (recipients.Length == 0)
            throw new BusinessValidationException(ErrorMessages.EMARA_REPORT_NO_RECIPIENTS);

        var report = await reportService.BuildAsync(WindowFor(date), cancellationToken);
        var sent = await reportService.SendAsync(report);

        return Ok(ApiResponse<EmaraReportSummary>.Success(EmaraReportSummary.From(report, recipients, sent)));
    }

    private EmaraReportWindow WindowFor(DateOnly? date)
    {
        var cutOff = reportService.Options.CutOffTime;

        // "date" is the run day, so the window is the one closing at the cut-off on it, opened the day before.
        return date is { } runDate
            ? EmaraReportWindow.ForDay(runDate.AddDays(-1), cutOff)
            : EmaraReportWindow.EndingAt(DateTime.UtcNow, cutOff);
    }
}
