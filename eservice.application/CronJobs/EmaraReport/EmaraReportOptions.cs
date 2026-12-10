using Microsoft.Extensions.Configuration;

namespace services.CronJobs.EmaraReport;

/// <summary>
/// إعدادات تقرير الإمارة اليومي - قسم <c>EmaraReport</c> في appsettings
/// </summary>
public sealed class EmaraReportOptions
{
    public const string SectionName = "EmaraReport";

    /// <summary>
    /// Turns the daily send off without unscheduling the job: the job still fires but sends nothing.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// The hour (Saudi time, 0-23) that, with <see cref="CutOffMinute"/>, closes one report day and opens the next.
    /// The job runs at that time and reports the licenses issued during the 24 hours before it, e.g. 5 (minute 0) =
    /// from 05:00 yesterday to 05:00 today.
    /// </summary>
    public int CutOffHour { get; set; } = 5;

    /// <summary>
    /// The minute (0-59) of <see cref="CutOffHour"/>, e.g. hour 11 + minute 30 = runs at 11:30 and reports
    /// 11:30 yesterday to 11:30 today. Optional, 0 when absent.
    /// </summary>
    public int CutOffMinute { get; set; }

    /// <summary>
    /// <see cref="CutOffHour"/> and <see cref="CutOffMinute"/> as one time of day, Saudi time.
    /// </summary>
    public TimeOnly CutOffTime => new(CutOffHour, CutOffMinute);

    public string[] Recipients { get; set; } = [];

    /// <summary>
    /// Email subject before the report date, e.g. "تقرير الاماره" -> "تقرير الاماره 2026-11-14".
    /// </summary>
    public string SubjectPrefix { get; set; } = DefaultSubjectPrefix;

    /// <summary>
    /// Attachment name before the report date, e.g. "EmaraReport" -> "EmaraReport2026-11-14.xlsx".
    /// </summary>
    public string FileNamePrefix { get; set; } = DefaultFileNamePrefix;

    private const string DefaultSubjectPrefix = "تقرير الاماره";
    private const string DefaultFileNamePrefix = "EmaraReport";

    public static EmaraReportOptions Read(IConfiguration configuration)
    {
        var options = configuration.GetSection(SectionName).Get<EmaraReportOptions>() ?? new EmaraReportOptions();

        if (options.CutOffHour is < 0 or > 23)
            throw new InvalidOperationException(
                $"{SectionName}:{nameof(CutOffHour)} must be between 0 and 23, but was {options.CutOffHour}."
            );

        if (options.CutOffMinute is < 0 or > 59)
            throw new InvalidOperationException(
                $"{SectionName}:{nameof(CutOffMinute)} must be between 0 and 59, but was {options.CutOffMinute}."
            );

        // A key present but left empty falls back to the default rather than sending a dateless subject or file.
        options.SubjectPrefix = string.IsNullOrWhiteSpace(options.SubjectPrefix)
            ? DefaultSubjectPrefix
            : options.SubjectPrefix.Trim();

        options.FileNamePrefix = string.IsNullOrWhiteSpace(options.FileNamePrefix)
            ? DefaultFileNamePrefix
            : options.FileNamePrefix.Trim();

        if (options.FileNamePrefix.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new InvalidOperationException(
                $"{SectionName}:{nameof(FileNamePrefix)} '{options.FileNamePrefix}' contains characters not allowed in a file name."
            );

        options.Recipients = options
            .Recipients.Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return options;
    }
}
