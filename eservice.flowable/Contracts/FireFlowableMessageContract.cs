using static core.Enum.Enum;

namespace integration.Contracts;

public sealed record FireFlowableMessageContract
{
    public string ProcessInstanceId { get; set; }
    public FlowableMessage MessageType { get; set; }
}
