using core.Models.ReplyMessages;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.services.Meetings.New.WriteModels;

namespace core.Models.Services.Meetings.Gatherings.New.WriteModels;

public class CreateGatheringModel : IModelMarker
{
    public CreateGatheringModel()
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
    public ReplyMessageModel? Note { get; set; }
}

public sealed class GatheringRequirementsCompletionModel : CreateGatheringModel
{
    public GatheringDetailsReadModel MeetingRequestDetails { get; set; }

    public GatheringRequestModificationDateModel MeetingDate { get; set; }
}
