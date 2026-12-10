using static core.Enum.Enum;

namespace core.Abstractions;

public abstract record DomainEvent
{
    public string RequestNumber { get; set; }
    public string ActorUserId { get; set; }
    public string Role { get; set; }
    public string ApplicantUserId { get; set; }
    public string? ExternalMessage { get; set; }
    public string? InternalMessage { get; set; }
    public ServiceType ServiceType { get; set; }
}
