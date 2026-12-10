namespace infra.Repository.Modules.Services.ApplicationRequests;

public class ApplicationNumberConfiguration
{
    /// <summary>
    /// First sequence issued for a prefix in a year; lower numbers are reserved for legacy/migrated requests.
    /// </summary>
    public long FirstSequence { get; set; } = 70_000;
}
