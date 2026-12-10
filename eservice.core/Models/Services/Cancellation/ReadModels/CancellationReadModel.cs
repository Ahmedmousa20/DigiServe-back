using core.Models.Payments;
using core.Models.Services.RequestActionLogs;
using Core.Entities;
using Core.Models.Login;

namespace core.Models.Services.Cancellation.ReadModels;

public class CancellationReadModel : TransactionEntityBase, IModelMarker
{
    public string RequestNumber { get; set; }
    public string ParentRequestNumber { get; set; }
    public string ApplicationNumber { get; set; }
    public string CancellationReason { get; set; }
    public string? AttachementUrl { get; set; }

    public string? RequestType { get; set; }
    public string? RequestTypeAr { get; set; }
    public DateTime? SentDate { get; set; }

    public string? Status { get; set; }

    public string? StatusAr { get; set; }

    public string? EntityName { get; set; }

    public string? EntityNameAr { get; set; }

    public string? CityAr { get; set; }
    public string? City { get; set; }

    public string? ApplicantName { get; set; }

    public string? AssigneeName { get; set; }
    public string? AssigneeNameAr { get; set; }

    // Popup fields...
    public string? ApplicantNameAr { get; set; }

    public string? ApplicantNationalId { get; set; }
    public DateTime? ApplicantBirthDate { get; set; }
    public string? ApplicantEmail { get; set; }
    public string? ApplicantPhoneNumber { get; set; }
    public string? ApplicantNationalityAr { get; set; }
    public string? ApplicantNationality { get; set; }
    public string? ApplicantGenderAr { get; set; }
    public string? ApplicantGender { get; set; }
    public string? ApplicantRegionAr { get; set; }
    public string? ApplicantRegion { get; set; }
    public string? ApplicantCityAr { get; set; }
    public string? ApplicantCity { get; set; }
    public string? ApplicantEducationLevelAr { get; set; }
    public string? ApplicantEducationLevel { get; set; }

    public int FKStatusId { get; set; }
    public int FKServiceId { get; set; }

    public ICollection<InvoiceModel> Invoice { get; set; } = new List<InvoiceModel>();

    public List<RequestActionLogModel> RequestActionLogs { get; set; } = new List<RequestActionLogModel>();
    public UserProfileModel CreationUser { get; set; }
}
