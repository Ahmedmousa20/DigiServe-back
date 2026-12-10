using core.Models.ReplyMessages;
using core.Models.Services;
using core.Models.Services.Meetings.Lectures.New.ReadModels;
using core.Models.Services.Meetings.Modification.WriteModels;
using core.Models.Services.Meetings.New.ReadModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.Lectures.New.WriteModels;

public class CreateLectureModel : IModelMarker
{
    public CreateLectureModel()
    {
        MeetingRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingHostExternalSpeakerModel = new();
        MeetingRequestApprovalModel = new();
        ServiceAttachmentModel = new();
    }

    public int Id { get; set; }
    public string? RequestNumber { get; set; }

    public MeetingRequestCategoryAndAddressModel? MeetingRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataModel? MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataModel? MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceModel? MeetingHostPlaceModel { get; set; }
    public ExternalSpeakerModel? MeetingHostExternalSpeakerModel { get; set; }
    public MeetingRequestApprovalModel? MeetingRequestApprovalModel { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }
    public ReplyMessageModel? Note { get; set; }
}

public sealed class LectureRequirementsCompletionModel : CreateLectureModel
{
    public MeetingRequestDetailsReadModel MeetingRequestDetails { get; set; }
    public MeetingRequestModificationDateModel MeetingDate { get; set; }
}
