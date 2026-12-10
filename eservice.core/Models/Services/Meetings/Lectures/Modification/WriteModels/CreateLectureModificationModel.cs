using System.Text.Json.Serialization;
using core.Models.Services.Meetings.Modification.ReadModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Lectures.Modification.WriteModels;

public class CreateLectureModificationModel : IModelMarker
{
    public int? Id { get; set; }
    public int FKParentId { get; set; }
    public string? RequestNumber { get; set; }

    [JsonPropertyName("meetingDate")]
    public MeetingRequestModificationDateModel? MeetingRequestModificationDateModel { get; set; }

    [JsonPropertyName("meetingHostPlaceModel")]
    public MeetingRequestModificationPlaceModel? MeetingRequestModificationPlaceModel { get; set; }

    [JsonPropertyName("declaration")]
    public MeetingRequestApprovalModel MeetingRequestApprovalModel { get; set; }

    [JsonPropertyName("meetingModifyReason")]
    public MeetingRequestModificationReasonModel MeetingRequestModificationReasonModel { get; set; }

    public MeetingModifyToggle MeetingModifyToggle { get; set; }
}

public sealed class LectureModificationRequirementsCompletionModel : CreateLectureModificationModel
{
    public MeetingModificationDetailsReadModel MeetingRequestDetails { get; set; }
}
