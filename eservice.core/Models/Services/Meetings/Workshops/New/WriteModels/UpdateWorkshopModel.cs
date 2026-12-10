using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services;

namespace core.Models.services.Meetings.Workshops.New.WriteModels;

public sealed record UpdateWorkshopModel : IModelMarker
{
    public UpdateWorkshopModel()
    {
        MeetingRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        ServiceAttachmentModel = new();
    }

    public int Id { get; set; }
    public string? RequestNumber { get; set; }
    public MeetingRequestCategoryAndAddressModel MeetingRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataModel MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataModel MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceModel MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalModel MeetingRequestApprovalModel { get; set; }
    public ServiceAttachmentModel ServiceAttachmentModel { get; set; }
}
