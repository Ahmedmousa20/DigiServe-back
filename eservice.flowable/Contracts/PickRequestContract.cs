namespace integration.Contracts;

public sealed record PickRequestContract
{
    public string ProcessInstanceId { get; set; }
    public string UserId { get; set; }
    public string Role { get; set; }
    public bool RequireLog { get; set; } = true;
    public string ExternalMessage { get; set; }
    public string InternalMessage { get; set; }
    public bool ReturnedAfterModification { get; set; }
    public bool ReturnedForModification { get; set; }
    public string? ActorRole { get; set; }
    public string? ActorUserId { get; set; }
}
