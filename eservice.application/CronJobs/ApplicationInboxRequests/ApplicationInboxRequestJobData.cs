using static core.Enum.Enum;

namespace services.CronJobs.ApplicationInboxRequests;

public class ApplicationInboxRequestJobData
{
    public string RequestNumber { get; set; }
    public Decision? Decision { get; set; }
    public string ActorUserId { get; set; }
    public string Role { get; set; }
    public ServiceType ServiceType { get; set; }
    public RequestProcessType ProcessType { get; set; }
    public string ApplicantUserId { get; set; }
    public string? InternalMessage { get; set; }
    public string? ExternalMessage { get; set; }
    public bool IsEventHeldOnSeparateDays { get; set; }
    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }
}
