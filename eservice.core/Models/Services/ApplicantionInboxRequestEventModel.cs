namespace core.Models.Services;

public abstract record ApplicantionInboxRequestEventModel
{
    public string RequestNumber { get; set; }
    public int FkStatusId { get; set; }
    public int FkServiceId { get; set; }
    public string ActorUserId { get; set; }
    public string Role { get; set; }
    public string ApplicantUserId { get; set; }
    public string? ExternalMessage { get; set; }
    public string? InternalMessage { get; set; }
}
