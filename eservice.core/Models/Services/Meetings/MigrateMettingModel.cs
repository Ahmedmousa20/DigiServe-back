using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings;

public class MigrateMettingModel : IModelMarker
{
    public DateTime CreationDate { get; set; }
    public string NetCreationUserId { get; set; }
    public string RequestNumber { get; set; }
    public int FKStatusId { get; set; }
    public string ApplicationNumber { get; set; }

    public MigrateMettingModel()
    {
        MeetingRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        ServiceAttachmentModel = new();
    }

    public MeetingRequestCategoryAndAddressModel? MeetingRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataModel? MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataModel? MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceModel? MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalModel? MeetingRequestApprovalModel { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }
}
