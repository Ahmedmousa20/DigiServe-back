using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Admin.Lookup;
using Core.Entities.Admin.Setting;
using core.Entities.Master;
using Core.Models.Auth;
using Microsoft.EntityFrameworkCore;

namespace core.Entities.Services;

[Table(nameof(RequestActionLog), Schema = nameof(Services))]
[PrimaryKey(nameof(Id))]
public class RequestActionLog : IEntityMarker
{
    public RequestActionLog()
    {
        CreationDate = DateTime.UtcNow;
    }

    public long Id { get; set; }
    public int FkActionTypeId { get; set; }
    public int FkEventTypeId { get; set; }
    public int FkStatusId { get; set; }
    public int FkProcessId { get; set; }
    public int FKServiceId { get; set; }
    public string? LicenseDocId { get; set; }
    public string? LicenseDocIdEn { get; set; }
    public string RequestNumber { get; set; }
    public string? CreationUserRole { get; set; }
    public string RoleNameAr { get; set; }
    public string RoleNameEn { get; set; }
    public string JsonValue { get; set; }
    public string FkApplicantUserId { get; set; }
    public string FkCreationUserId { get; set; }
    public DateTime CreationDate { get; set; }
    public string ApplicationNumber { get; set; }

    // No length limit: these copy the decision notes, which can exceed 1000 characters.
    public string? InternalMessage { get; set; }

    public string? ExternalMessage { get; set; }

    [ForeignKey(nameof(FkApplicantUserId))]
    public ApplicationUser ApplicationUser { get; set; }

    [ForeignKey(nameof(FkCreationUserId))]
    public ApplicationUser CreationUser { get; set; }

    [ForeignKey(nameof(FkEventTypeId))]
    public EnumValue EventType { get; set; }

    [ForeignKey(nameof(FkActionTypeId))]
    public EnumValue ActionType { get; set; }

    [ForeignKey(nameof(FkStatusId))]
    public Status Status { get; set; }

    [ForeignKey(nameof(FkProcessId))]
    public EnumValue Process { get; set; }

    [ForeignKey(nameof(FKServiceId))]
    public Service Service { get; set; }
}
