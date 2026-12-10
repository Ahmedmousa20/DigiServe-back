using core.Models.ReplyMessages;
using core.Models.services.Meetings.Lectures.New.WriteModels;

namespace core.Models.Services.Meetings.Lectures.New.WriteModels;

public sealed class UpdateLectureModel : CreateLectureModel, IModelMarker
{
    public UpdateLectureModel()
    {
        MeetingRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        ServiceAttachmentModel = new();
    }

    public ReplyMessageModel Note { get; set; }
}
