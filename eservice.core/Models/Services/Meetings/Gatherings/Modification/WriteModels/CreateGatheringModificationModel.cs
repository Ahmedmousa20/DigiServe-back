using System.Text.Json.Serialization;
using core.Models.Services.Meetings.Gatherings.Modification.ReadModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Gatherings.Modification.WriteModels;

public class CreateGatheringModificationModel : IModelMarker
{
    public int? Id { get; set; }
    public int FkParentId { get; set; }
    public string? RequestNumber { get; set; }

    [JsonPropertyName("meetingDate")]
    public GatheringRequestModificationDateModel? MeetingRequestModificationDateModel { get; set; }

    [JsonPropertyName("meetingHostPlaceModel")]
    public MeetingRequestModificationPlaceModel? MeetingRequestModificationPlaceModel { get; set; }

    [JsonPropertyName("declaration")]
    public MeetingRequestApprovalModel MeetingRequestApprovalModel { get; set; }

    [JsonPropertyName("meetingModifyReason")]
    public MeetingRequestModificationReasonModel MeetingRequestModificationReasonModel { get; set; }

    public MeetingModifyToggle MeetingModifyToggle { get; set; }
}

public sealed class GatheringModificationRequirementsCompletionModel : CreateGatheringModificationModel
{
    public GatheringModificationDetailsReadModel MeetingRequestDetails { get; set; }
}
