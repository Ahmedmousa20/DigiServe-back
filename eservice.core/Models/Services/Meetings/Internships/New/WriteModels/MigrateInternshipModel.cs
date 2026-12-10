using core.Models.Services;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.services.Meetings.Internships.New.WriteModels;

public class MigrateInternshipModel : IModelMarker
{
    public DateTime CreationDate { get; set; }
    public string NetCreationUserId { get; set; }
    public string RequestNumber { get; set; }
    public int FKStatusId { get; set; }
    public string ApplicationNumber { get; set; }

    public MigrateInternshipModel()
    {
        MeetingRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        ServiceAttachmentModel = new();
    }

    public InternshipRequestCategoryAndAddressModel? MeetingRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataModel? MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataModel? MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceModel? MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalModel? MeetingRequestApprovalModel { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }
}
