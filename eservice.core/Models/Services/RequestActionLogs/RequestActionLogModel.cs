using Core.Models.Admin.Lookup;
using Core.Models.Setting;

namespace core.Models.Services.RequestActionLogs;

public sealed class RequestActionLogModel : IModelMarker
{
    public long Id { get; set; }
    public int FkActionTypeId { get; set; }
    public int FkEventTypeId { get; set; }
    public int FkStatusId { get; set; }
    public int FkProcessId { get; set; }
    public string? LicenseDocId { get; set; }
    public string RequestNumber { get; set; }
    public string? CreationUserRole { get; set; }
    public string JsonValue { get; set; }
    public string FkApplicantUserId { get; set; }
    public string FkCreationUserId { get; set; }
    public DateTime CreationDate { get; set; }
    public string ApplicationNumber { get; set; }

    public string? InternalMessage { get; set; }

    public string? ExternalMessage { get; set; }
    public string RoleNameAr { get; set; }
    public string RoleNameEn { get; set; }
    public string? ActorFullNameAr { get; set; }
    public string? ActorFullNameEn { get; set; }

    public RequestActionLogUser? CreationUser { get; set; }

    public EnumValueModel EventType { get; set; }

    public EnumValueModel ActionType { get; set; }
    public StatusModel Status { get; set; }
    public EnumValueModel Process { get; set; }
}
