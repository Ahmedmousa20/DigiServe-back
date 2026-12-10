using core.Models.ReplyMessages;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.Internships.New.ReadModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Internships.New.WriteModels;

public class CreateInternshipModel : IModelMarker
{
    public CreateInternshipModel()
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
    public InternshipRequestCategoryAndAddressModel? MeetingRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataModel? MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataModel? MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceModel? MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalModel? MeetingRequestApprovalModel { get; set; }
    public ServiceAttachmentModel? ServiceAttachmentModel { get; set; }
    public ReplyMessageModel? Note { get; set; }
}

public sealed class InternshipRequirementsCompletionModel : CreateInternshipModel
{
    public InternshipDetailsReadModel MeetingRequestDetails { get; set; }
    public InternshipRequestModificationDateModel MeetingDate { get; set; }
}
