using core.Models.Services;

namespace services.Modules.services.ApplicationInboxRequests.Events.RequestFeesPaid;

public sealed record ApplicationInboxRequestFeesPaidModel : ApplicantionInboxRequestEventModel
{
    public double Fees { get; set; }
}
