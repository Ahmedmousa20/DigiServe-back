using static core.Enum.Enum;

namespace integration.Models;

public class CompleteDecisionRequestModel
{
    public Decision Decision { get; set; } = default!;
    public string CurrentUserId { get; set; } = default!;
    public string Role { get; set; } = default!;
    public ForcedReviewLevel? ForcedReviewLevel { get; set; }
}
