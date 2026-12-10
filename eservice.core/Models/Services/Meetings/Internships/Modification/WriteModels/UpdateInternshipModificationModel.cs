using System.Text.Json.Serialization;
using core.Models.ReplyMessages;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Internships.Modification.WriteModels;

public record UpdateInternshipModificationModel
{
    public int? Id { get; set; }
    public int FkParentId { get; set; }
    public string? RequestNumber { get; set; }

    [JsonPropertyName("meetingDate")]
    public InternshipRequestModificationDateModel? MeetingRequestModificationDateModel { get; set; }

    [JsonPropertyName("meetingHostPlaceModel")]
    public MeetingRequestModificationPlaceModel? MeetingRequestModificationPlaceModel { get; set; }

    [JsonPropertyName("declaration")]
    public MeetingRequestApprovalModel MeetingRequestApprovalModel { get; set; }

    [JsonPropertyName("meetingModifyReason")]
    public MeetingRequestModificationReasonModel MeetingRequestModificationReasonModel { get; set; }

    public MeetingModifyToggle MeetingModifyToggle { get; set; }

    public ReplyMessageModel? Note { get; set; }
}
