using core.Models.Services.EventsReports.WriteModels;

namespace core.Models.Services.EventsReports.ReadModels;
public class EventReportWrapperModel
{
    public ReportBaseRequestReadModel? ReportBaseRequest { get; set; }
    public MainEventReportModel? MainEventReport { get; set; }
}
