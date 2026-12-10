using Core.FilterParamsModels;

namespace core.FilterParamsModels.Audit;

public class AuditLogFilterParams : BaseFilterParams
{
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public string? Action { get; set; }
    public string? Module { get; set; }
    public string? ReferenceNumber { get; set; }
    public int? ActorProfileId { get; set; }
    public string? ActorUserId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public override string Schema => "Audit";
}
