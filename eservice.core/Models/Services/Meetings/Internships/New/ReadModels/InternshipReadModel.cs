using System.ComponentModel.DataAnnotations.Schema;
using Core.Entities.Auth;
using core.Entities.Lookup;
using core.Models.Payments;
using core.Models.services;
using core.Models.services.Meetings.New.ReadModels;
using core.Models.Services.RequestActionLogs;

namespace core.Models.Services.Meetings.Internships.New.ReadModels;

public sealed record InternshipReadModel : IModelMarker
{
    public int Id { get; set; }
    public string? OrganizationTechnicalVocationalInternshipDocId { get; set; }

    /// <summary>
    /// رقم الاعتماد المهني
    /// </summary>
    public string? ProfessionalAccreditationNumber { get; set; }
    public string IssueDateHijri { get; set; }

    public string DueDateHijri { get; set; }
    public int FKInternshipTypeId { get; set; }

    [ForeignKey(nameof(FKInternshipTypeId))]
    public LookUp InternshipType { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime IssueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - ميلادي
    /// </summary>
    public DateTime DueDateGregorian { get; set; }

    /// <summary>
    ///  تاريخ البداية - هجري
    /// </summary>
    /// <summary>
    ///  تاريخ النهاية - هجري
    /// </summary>
    public int? FkStatusId { get; set; } = default!;
    public string? StatusNameAr { get; set; } = default!;
    public string? StatusNameEn { get; set; } = default!;
    public string? RequestNumber { get; set; }
    public string? ApplicationNumber { get; set; }

    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }
    public UserProfile? CreationUser { get; set; }
    public InternshipCategoryAndAddressReadModel InternshipCategoryAndAddressModel { get; set; }
    public MeetingRequestDataReadModel MeetingRequestDataModel { get; set; }
    public MeetingRequestOwnerDataReadModel MeetingRequestOwnerDataModel { get; set; }
    public MeetingHostPlaceReadModel MeetingHostPlaceModel { get; set; }
    public MeetingRequestApprovalReadModel MeetingRequestApprovalModel { get; set; }
    public ApplicantInboxRequestModel ApplicationInboxRequest { get; set; }
    public ServiceAttachmentModel ServiceAttachments { get; set; }
    public List<RelatedRequestsModel> RelatedRequestsModel { get; set; }
    public List<RequestActionLogModel> RequestActionLogs { get; set; }

    public InvoiceModel Invoice { get; set; }
    public InternshipDetailsReadModel MeetingRequestDetails { get; set; }

    public InternshipReadModel()
    {
        InternshipCategoryAndAddressModel = new();
        MeetingRequestDataModel = new();
        MeetingRequestOwnerDataModel = new();
        MeetingHostPlaceModel = new();
        MeetingRequestApprovalModel = new();
        Invoice = new();
    }

    public InternshipReadModel(
        int id,
        string? requestNumber,
        InternshipCategoryAndAddressReadModel internshipCategoryAndAddressModel,
        MeetingRequestDataReadModel meetingRequestDataModel,
        MeetingRequestOwnerDataReadModel meetingRequestOwnerDataModel,
        MeetingHostPlaceReadModel meetingHostPlaceModel,
        MeetingRequestApprovalReadModel meetingRequestApprovalModel,
        ApplicantInboxRequestModel applicantInboxRequestModel,
        InvoiceModel invoice
    )
    {
        Id = id;
        RequestNumber = requestNumber;
        InternshipCategoryAndAddressModel = internshipCategoryAndAddressModel;
        MeetingRequestDataModel = meetingRequestDataModel;
        MeetingRequestOwnerDataModel = meetingRequestOwnerDataModel;
        MeetingHostPlaceModel = meetingHostPlaceModel;
        MeetingRequestApprovalModel = meetingRequestApprovalModel;
        ApplicationInboxRequest = applicantInboxRequestModel;
        Invoice = invoice;
    }
}
