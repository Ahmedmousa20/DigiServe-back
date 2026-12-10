using Core.Entities;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using Core.Entities.Auth;
using core.Entities.services;
using core.Models.Admin.Lookup;
using core.Models.Payments;
using core.Models.services.Meetings.New.WriteModels;
using core.Models.Services.RequestActionLogs;

namespace core.Models.Services.Meetings.Modification.ReadModels;

public class MeetingModificationReadModel : TransactionEntityBase, IModelMarker
{
    public string RequestNumber { get; set; }
    public string ApplicationNumber { get; set; }

    /// <summary>المنطقة</summary>
    public int? RegionId { get; set; }

    /// <summary>المدينة</summary>
    public int? CityId { get; set; }

    /// <summary>تصنيف الموقع</summary>
    public int? LocationCategoryId { get; set; }

    /// <summary>الموقع</summary>
    public int? LocationId { get; set; }

    public double? NumberRegions { get; set; }
    public double? AmountOfRentedArea { get; set; }

    public string RequestAssigneeNameAr { get; set; }
    public string RequestAssigneeNameEn { get; set; }
    public string NameEn { get; set; }

    public string NameAr { get; set; }

    public string ShortName { get; set; }

    public string? EditReason { get; set; }

    public TimeOnly? IssueAppointment { get; set; }
    public TimeOnly? DueAppointment { get; set; }

    public DateTime CreationDate { get; set; }

    public DateTime? IssueDateGregorian { get; set; }
    public DateTime? DueDateGregorian { get; set; }

    public string? IssueDateHijri { get; set; }
    public string? DueDateHijri { get; set; }

    public bool IsActive { get; set; }
    public bool IsDateChanged { get; set; }
    public bool IsPlaceChanged { get; set; }
    public string? EntityNameAr { get; set; }
    public string? EntityNameEn { get; set; }

    public int? EntityId { get; set; }
    public int? FkLinkedAccountId { get; set; }

    public SubLookupModel? City { get; set; }

    public LookupModel? Region { get; set; }

    public LookupModel? LocationCategory { get; set; }

    public CapabilitiesHeadquarter? Location { get; set; }

    // =====================
    // Inbox/extra (NOT persisted)
    // =====================
    public string? EmployeeNameAr { get; set; }

    public string? EmployeeName { get; set; }

    public string? StatusNameAr { get; set; }

    public string? StatusName { get; set; }

    public int? StatusId { get; set; }

    public string? ServiceNameAr { get; set; }

    public string? ServiceName { get; set; }

    public string? BaseStatusNameAr { get; set; }

    public string? BaseStatusName { get; set; }

    public int? BaseStatusId { get; set; }

    public string? BaseCityNameAr { get; set; }

    public string? BaseCityName { get; set; }

    public string? BaseLocationNameAr { get; set; }

    public string? BaseLocationName { get; set; }

    public string? BaseRegionAr { get; set; }

    public string? BaseRegion { get; set; }

    public string? CityNameAr { get; set; }

    public string? CityName { get; set; }

    public string? LocationNameAr { get; set; }

    public string? LocationName { get; set; }

    public string? RegionNameAr { get; set; }

    public string? RegionName { get; set; }

    public int? DurationDays { get; set; }

    // Halls/areas
    public int NumberHalls { get; set; }

    public double TotalArea { get; set; }

    public double? EffectiveRentedArea { get; set; }

    public List<MeetingRequestHallSummaryReadModel> Halls { get; set; } = new();

    public ApplicationInboxRequest? ApplicationInbox { get; set; }

    public List<InvoiceModel> Invoice { get; set; } = new();

    public List<RequestActionLogModel> RequestActionLogs { get; set; }
    public MeetingRequestApprovalModel MeetingRequestApprovalModel { get; set; }
    public UserProfile CreationUser { get; set; }
    public bool? ConditionsAndTermsApproval { get; init; }
    public bool? FinancialFeesApproval { get; init; }
    public bool? InformationCorrectApproval { get; init; }
}
