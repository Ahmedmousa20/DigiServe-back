using System.Text.Json.Serialization;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.Meetings.Workshops.Modification.ReadModels;

namespace core.Models.Services.Meetings.Workshops.Modification.WriteModels;

public class CreateWorkshopModificationModel : IModelMarker
{
    public int? Id { get; set; }
    public int FKParentId { get; set; }
    public string? RequestNumber { get; set; }

    [JsonPropertyName("meetingDate")]
    public WorkshopRequestModificationDateModel? MeetingRequestModificationDateModel { get; set; }

    [JsonPropertyName("meetingHostPlaceModel")]
    public MeetingRequestModificationPlaceModel? MeetingRequestModificationPlaceModel { get; set; }

    [JsonPropertyName("declaration")]
    public MeetingRequestApprovalModel MeetingRequestApprovalModel { get; set; }

    [JsonPropertyName("meetingModifyReason")]
    public MeetingRequestModificationReasonModel MeetingRequestModificationReasonModel { get; set; }

    public MeetingModifyToggle MeetingModifyToggle { get; set; }
}

public sealed class WorkshopModificationRequirementsCompletionModel : CreateWorkshopModificationModel
{
    public WorkshopModificationDetailsReadModel MeetingRequestDetails { get; set; }
}
