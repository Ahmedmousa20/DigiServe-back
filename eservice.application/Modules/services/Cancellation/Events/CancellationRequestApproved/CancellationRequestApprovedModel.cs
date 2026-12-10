using core.Models.Services;

namespace services.Modules.services.Cancellation.Events.CancellationRequestApproved;

public sealed record CancellationRequestApprovedModel() : ApplicantionInboxRequestEventModel
{
    public string CancellationReason { get; set; }
}
