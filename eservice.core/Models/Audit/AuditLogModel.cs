namespace core.Models.Audit;

public class AuditLogModel
{
    public long Id { get; set; }
    public string EntityType { get; set; }
    public string EntityId { get; set; }
    public string Action { get; set; }
    public string? Module { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public string? ChangedFields { get; set; }
    public string? AttachmentDocId { get; set; }
    public string? Notes { get; set; }
    public int? ActorProfileId { get; set; }
    public string? ActorUserId { get; set; }
    public string? ActorNameAr { get; set; }
    public string? ActorNameEn { get; set; }
    public string? ActorRoles { get; set; }
    public string? ActorIp { get; set; }
    public DateTime OccurredAtUtc { get; set; }
}
