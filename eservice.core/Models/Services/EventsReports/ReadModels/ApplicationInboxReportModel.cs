using static core.Enum.Enum;

namespace core.Models.Services;

public sealed class ApplicationInboxReportModel
{
    public string? RequestNumber { get; set; }
    public string ApplicationNumber { get; set; }
    public string? ShortName { get; set; }
    public DateTime? DueDateGregorian { get; set; }

    public string? ServiceNameEn { get; set; }
    public string? ServiceNameAr { get; set; }

    public EventReportStatus? ReportStatus { get; set; }
    public int? DaysSinceEventEnd { get; set; }

    public int? FkServiceId { get; set; }
}
