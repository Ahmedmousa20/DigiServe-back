namespace core.Models.Services.Meetings.New.WriteModels.Internal;

public sealed record UpdateInternalMeetingRequestModel
{
    public string RequestNumber { get; set; }
    public UpdateInternalMeetingRequestDateModel? DateModel { get; set; }
    public UpdateInternalMeetingRequestNameModel? NameModel { get; set; }
}
