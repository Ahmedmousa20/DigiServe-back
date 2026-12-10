using static core.Enum.Enum;

namespace integration.Contracts;

public sealed record TakeDecisionContract
{
    public string ProcessInstanceId { get; set; }
    public Decision Decision { get; set; }
    public string UserId { get; set; }
    public string Role { get; set; }
    public bool FinalDecision { get; set; }
    public string? InternalMessage { get; set; }
    public string? ExternalMessage { get; set; }

    /// <summary>
    /// Unused now, reserved for future use
    /// </summary>
    public ForcedReviewLevel? ForcedReviewLevel { get; set; } = null!;
    public string? ActorRole { get; set; }
    public string? ActorUserId { get; set; }
}
