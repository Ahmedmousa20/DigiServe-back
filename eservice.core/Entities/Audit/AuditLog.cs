using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Audit;

// Generic, append-only audit trail shared by every service. Rows must outlive the records they
// describe, so there are no foreign keys or navigations. The column names deliberately avoid
// CreationDate/CreationUserId/LastUpdateDate/LastUpdateUserId/IsActive: EServiceChangesInterceptor
// stamps and soft-deletes by those property names.
[Table(nameof(AuditLog), Schema = "Audit")]
[PrimaryKey(nameof(Id))]
[Index(nameof(EntityType), nameof(EntityId), nameof(OccurredAtUtc))]
[Index(nameof(ActorProfileId), nameof(OccurredAtUtc))]
[Index(nameof(Action), nameof(OccurredAtUtc))]
[Index(nameof(OccurredAtUtc))]
public class AuditLog : IEntityMarker
{
    public long Id { get; set; }

    /// <summary>
    /// The audited record's type, e.g. "UserProfile".
    /// </summary>
    [StringLength(100)]
    public string EntityType { get; set; }

    /// <summary>
    /// The audited record's key as text, so int and string keys both fit.
    /// </summary>
    [StringLength(100)]
    public string EntityId { get; set; }

    /// <summary>
    /// Business action code, e.g. "EXTERNAL_ACCOUNT_DATA_UPDATED".
    /// </summary>
    [StringLength(100)]
    public string Action { get; set; }

    /// <summary>
    /// The service that wrote the row, e.g. "Accounts".
    /// </summary>
    [StringLength(100)]
    public string? Module { get; set; }

    /// <summary>
    /// A business reference to search by (request number, national id, ...).
    /// </summary>
    [StringLength(250)]
    public string? ReferenceNumber { get; set; }

    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }

    /// <summary>
    /// Comma-separated top-level keys that differ between BeforeJson and AfterJson.
    /// </summary>
    [StringLength(1000)]
    public string? ChangedFields { get; set; }

    /// <summary>
    /// File-server id of the supporting document.
    /// </summary>
    [StringLength(450)]
    public string? AttachmentDocId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public int? ActorProfileId { get; set; }

    [StringLength(450)]
    public string? ActorUserId { get; set; }

    [StringLength(600)]
    public string? ActorNameAr { get; set; }

    [StringLength(600)]
    public string? ActorNameEn { get; set; }

    [StringLength(500)]
    public string? ActorRoles { get; set; }

    [StringLength(64)]
    public string? ActorIp { get; set; }

    public DateTime OccurredAtUtc { get; set; }
}
