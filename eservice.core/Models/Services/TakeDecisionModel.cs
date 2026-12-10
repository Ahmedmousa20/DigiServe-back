using core.Models.ReplyMessages;
using static core.Enum.Enum;

namespace core.Models.Services;

public sealed record TakeDecisionModel(
    string RequestNumber,
    Decision Decision,
    bool FinalDecision,
    bool UpgradeToManager,
    ReplyMessageModel Message
);
