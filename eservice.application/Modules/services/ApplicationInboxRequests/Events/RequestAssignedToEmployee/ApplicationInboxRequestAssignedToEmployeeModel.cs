using core.Models.Services;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestAssignedToEmployee;

public sealed record ApplicationInboxRequestAssignedToEmployeeModel : ApplicantionInboxRequestEventModel
{
    public string AssignedUserId { get; set; }
}
