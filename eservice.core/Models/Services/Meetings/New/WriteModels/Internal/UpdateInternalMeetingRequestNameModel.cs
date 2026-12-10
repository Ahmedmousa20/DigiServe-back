namespace core.Models.Services.Meetings.New.WriteModels.Internal;

public sealed record UpdateInternalMeetingRequestNameModel
{
    public string NameEn { get; set; }
    public string NameAr { get; set; }
    public string? ShortName { get; set; }
}
