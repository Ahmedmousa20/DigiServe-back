namespace services.Common.Audit;

/// <summary>
/// One audit entry. <paramref name="Before"/> and <paramref name="After"/> must be flat snapshot
/// DTOs, never EF entities (their navigations form cycles the serializer cannot handle).
/// </summary>
public sealed record AuditLogRequest<TSnapshot>(
    string EntityType,
    string EntityId,
    string Action,
    TSnapshot? Before,
    TSnapshot? After
)
    where TSnapshot : class
{
    public string? Module { get; init; }
    public string? ReferenceNumber { get; init; }
    public string? AttachmentDocId { get; init; }
    public string? Notes { get; init; }
}
