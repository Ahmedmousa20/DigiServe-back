using Core.Entities.Auth;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services.RequestActionLogs;

namespace core.Models.Services.Meetings.Gatherings.New.ReadModels;

public sealed record GatheringReadModel : IModelMarker
{
    public int Id { get; set; }

    public string? RequestNumber { get; set; }

    public string? ApplicationNumber { get; set; }
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }
    public MeetingRequestCategoryAndAddressReadModel MeetingRequestCategoryAndAddressModel { get; set; }
    public MeetingRequestDataReadModel MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataReadModel MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceReadModel MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalReadModel MeetingRequestApprovalModel { get; set; }
    public List<ServiceAttachmentModel> ServiceAttachment { get; set; }
    public ApplicantInboxRequestModel ApplicationInboxRequest { get; set; }
    public List<RelatedRequestsModel> RelatedRequestsModel { get; set; }
    public List<RequestActionLogModel> RequestActionLogs { get; set; }
    public InvoiceModel Invoice { get; set; }
    public GatheringDetailsReadModel MeetingRequestDetails { get; set; }
    public UserProfile? CreationUser { get; set; }

    public GatheringReadModel()
    {
        MeetingRequestCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        Invoice = new();
        RequestActionLogs = new();
    }

    public GatheringReadModel(
        int id,
        string? requestNumber,
        MeetingRequestCategoryAndAddressReadModel meetingRequestCategoryAndAddressModel,
        MeetingRequestDataReadModel meetingRequestDataModel,
        MeetingRequestOwnerDataReadModel meetingRequestOwnerDataModel,
        MeetingHostPlaceReadModel meetingHostPlaceModel,
        MeetingRequestApprovalReadModel meetingRequestApprovalModel,
        InvoiceModel invoice,
        List<RequestActionLogModel> requestActionLogs
    )
    {
        Id = id;
        RequestNumber = requestNumber;
        MeetingRequestCategoryAndAddressModel = meetingRequestCategoryAndAddressModel;
        MeetingRequestDataModel = meetingRequestDataModel;
        MeetingRequestOwnerDataModel = meetingRequestOwnerDataModel;
        MeetingHostPlaceModel = meetingHostPlaceModel;
        MeetingRequestApprovalModel = meetingRequestApprovalModel;
        Invoice = invoice;
        RequestActionLogs = requestActionLogs;
    }
}
