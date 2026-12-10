namespace services.CronJobs.EmaraReport;

/// <summary>
/// The 24 hours one Emara report covers, from the cut-off time on <see cref="ReportDate"/> to the cut-off time on the
/// next day, in Saudi time and in UTC.
/// </summary>
public readonly record struct EmaraReportWindow(DateTime FromLocal, DateTime ToLocal, DateTime FromUtc, DateTime ToUtc)
{
    // Riyadh, UTC+3. Not the Windows id "Arabian Standard Time": that one is Abu Dhabi / Muscat, UTC+4.
    // .NET resolves the IANA id on Windows and Linux alike.
    public static readonly TimeZoneInfo SaudiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Riyadh");

    /// <summary>
    /// The day the window starts on: the 05:00 run on the 15th covers the 14th.
    /// </summary>
    public DateOnly ReportDate => DateOnly.FromDateTime(FromLocal);

    /// <summary>
    /// The window that closes at the latest cut-off at or before <paramref name="utcInstant"/> - what the daily job
    /// reports when it fires at that instant.
    /// </summary>
    public static EmaraReportWindow EndingAt(DateTime utcInstant, TimeOnly cutOff)
    {
        var saudiInstant = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(utcInstant, DateTimeKind.Utc),
            SaudiTimeZone
        );

        var toLocal = saudiInstant.Date.Add(cutOff.ToTimeSpan());

        if (toLocal > saudiInstant)
            toLocal = toLocal.AddDays(-1);

        return ForDay(DateOnly.FromDateTime(toLocal.AddDays(-1)), cutOff);
    }

    /// <summary>
    /// The window starting at the cut-off time on <paramref name="reportDate"/> and ending at the cut-off time on
    /// the next day.
    /// </summary>
    public static EmaraReportWindow ForDay(DateOnly reportDate, TimeOnly cutOff)
    {
        var fromLocal = reportDate.ToDateTime(cutOff);
        var toLocal = fromLocal.AddDays(1);

        return new EmaraReportWindow(
            fromLocal,
            toLocal,
            TimeZoneInfo.ConvertTimeToUtc(fromLocal, SaudiTimeZone),
            TimeZoneInfo.ConvertTimeToUtc(toLocal, SaudiTimeZone)
        );
    }
}
