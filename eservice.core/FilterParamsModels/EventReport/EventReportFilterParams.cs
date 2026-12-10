using Core.FilterParamsModels;

namespace core.FilterParamsModels.EventReport;

public class EventReportFilterParams : BaseFilterParams
{
    public string? ApplicationNumber { get; set; }
    public DateTime? DueDateGregorianFrom { get; set; }
    public DateTime? DueDateGregorianTo { get; set; }
    public int? FkServiceId { get; set; }
    public int? ReportStatusId { get; set; }
    public override string Schema => "Setting";
}
