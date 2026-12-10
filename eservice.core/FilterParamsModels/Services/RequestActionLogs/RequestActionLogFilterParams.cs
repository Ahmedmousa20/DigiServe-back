using Core.FilterParamsModels;

namespace core.FilterParamsModels.Services.RequestActionLogs;

public class RequestActionLogFilterParams : BaseFilterParams
{
    public int? FkStatusId { get; set; }
    public string? RequestNumber { get; set; }
    public string? ApplicationNumber { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public override string Schema => nameof(Services);
}
