namespace integration.Models;

public class FlowableCallbackModel
{
    public string Status { get; set; } = null!;
    public string? Decision { get; set; }
    public string ApplicantUserId { get; set; }
    public int LinkedAccountId { get; set; }
    public int ApplicantUserProfileId { get; set; }
    public int ApplicationInboxId { get; set; }
    public string RequestNumber { get; set; }
    public bool IsGovernment { get; set; }
    public string LastAssigneeUserId { get; set; }
    public string lastAssigneeRole { get; set; }
    public string CurrentAssigneeUserId { get; set; }
    public string CurrentAssigneeRole { get; set; }
    public string ProcessInstanceId { get; set; } = null!;
    public string ServiceType { get; set; }
    public string? InternalMessage { get; set; }
    public string? ExternalMessage { get; set; }
    public bool RequireLog { get; set; }
    public bool ReturnedForModification { get; set; }
    public bool ReturnedAfterModification { get; set; }
    public bool IsEventHeldOnSeparateDays { get; set; }
    public bool IsNeedCivilDefenseBeforeLicenseIssued { get; set; }
}
