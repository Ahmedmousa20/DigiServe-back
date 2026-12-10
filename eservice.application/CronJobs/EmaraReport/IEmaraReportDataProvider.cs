namespace services.CronJobs.EmaraReport;

public interface IEmaraReportDataProvider
{
    /// <summary>
    /// الفعاليات الجديدة التي صدر ترخيصها لأول مرة خلال الفترة [<paramref name="fromUtc"/>, <paramref name="toUtc"/>)
    /// </summary>
    Task<IReadOnlyList<EmaraReportRow>> GetNewEventsLicensedAsync(
        DateTime fromUtc,
        DateTime toUtc,
        CancellationToken cancellationToken = default
    );
}
