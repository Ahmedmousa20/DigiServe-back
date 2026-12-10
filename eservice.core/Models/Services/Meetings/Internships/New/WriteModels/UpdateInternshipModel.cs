using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Internships.New.WriteModels;

public sealed class UpdateInternshipModel : IModelMarker
{
    public UpdateInternshipModel()
    {
        InternshipRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        ServiceAttachmentModel = new();
    }

    public int Id { get; set; }
    public string? RequestNumber { get; set; }
    public InternshipRequestCategoryAndAddressModel? InternshipRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataModel? MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataModel? MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceModel? MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalModel? MeetingRequestApprovalModel { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }
}
