namespace core.Models.Services.EventsReports.ReadModels;

public sealed class RequiredEventReportCheckModel
{
    public string? RequestNumber { get; set; }

    public string? ApplicationNumber { get; set; }

    public bool HasOverdueRequiredReport { get; set; }
}
