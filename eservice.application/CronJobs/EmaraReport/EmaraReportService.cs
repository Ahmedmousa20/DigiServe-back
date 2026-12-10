using System.Globalization;
using Microsoft.Extensions.Configuration;
using MimeKit;
using MimeKit.Text;
using Services.Email;
using services.Templates;

namespace services.CronJobs.EmaraReport;

public sealed class EmaraReportService(
    IConfiguration configuration,
    IEmaraReportDataProvider dataProvider,
    IEmailService emailService
) : IEmaraReportService
{
    // Um Al-Qura, the official Saudi Hijri calendar. One shared instance: the calendar is stateless.
    private static readonly UmAlQuraCalendar HijriCalendar = new();

    public EmaraReportOptions Options { get; } = EmaraReportOptions.Read(configuration);

    public async Task<EmaraReportFile> BuildAsync(EmaraReportWindow window, CancellationToken cancellationToken = default)
    {
        var rows = await dataProvider.GetNewEventsLicensedAsync(window.FromUtc, window.ToUtc, cancellationToken);

        var reportDate = ToHijri(window.ReportDate);

        return new EmaraReportFile(
            window,
            rows,
            Subject: $"{Options.SubjectPrefix} {reportDate}",
            FileName: $"{Options.FileNamePrefix}{reportDate}.xlsx",
            Content: EmaraReportExcelBuilder.Build(rows)
        );
    }

    public Task<bool> SendAsync(EmaraReportFile report)
    {
        var hasEvents = report.Rows.Count > 0;

        var body = new TextPart(TextFormat.Html) { Text = EmailTemplates.BuildEmaraReportEmailTemplate(hasEvents) };

        // With no licensed events the email only says so; an empty sheet is not attached.
        var attachment = hasEvents
            ? new MimePart(EmaraReportExcelBuilder.ContentType)
            {
                Content = new MimeContent(new MemoryStream(report.Content)),
                ContentDisposition = new ContentDisposition(ContentDisposition.Attachment),
                ContentTransferEncoding = ContentEncoding.Base64,
                FileName = report.FileName,
            }
            : null;

        return emailService.Send(Options.Recipients, report.Subject, body, mimePart: attachment);
    }

    /// <summary>
    /// The report day in Hijri as day-month-year without leading zeros, e.g. "25-5-1448", the form the recipients already
    /// use for the report files.
    /// </summary>
    private static string ToHijri(DateOnly date)
    {
        var day = date.ToDateTime(TimeOnly.MinValue);

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{HijriCalendar.GetDayOfMonth(day)}-{HijriCalendar.GetMonth(day)}-{HijriCalendar.GetYear(day)}"
        );
    }
}
