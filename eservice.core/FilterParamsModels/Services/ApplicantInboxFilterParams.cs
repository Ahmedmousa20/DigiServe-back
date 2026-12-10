using Core.FilterParamsModels;

namespace core.FilterParamsModels.services;

public class ApplicantInboxFilterParams : BaseFilterParams
{
    public string? RequestNumber { get; set; }
    public string? ApplicationNumber { get; set; }
    public string? ServiceNameAr { get; set; }
    public string? ServiceNameEn { get; set; }
    public string? StatusNameAr { get; set; }

    public string? StatusNameEn { get; set; }
    public string? ShortName { get; set; }
    public string ProcessNameAr { get; set; }
    public string ProcessNameEn { get; set; }

    public DateTime? CreationDateFrom { get; set; }
    public DateTime? CreationDateTo { get; set; }
    public DateTime? EventDateFrom { get; set; }
    public DateTime? EventDateTo { get; set; }

    public int? CreationUserId { get; set; }

    public int? FKStatusId { get; set; }
    public int? FKServiceId { get; set; }
    public int? ProcessId { get; set; }
    public int[]? ApplicantUnderProcessingStatusIds { get; set; }

    public bool? Visible { get; set; }
    public int? EntityTypeId { get; set; }

    public override string Schema => "Services";
    public string? EmployeeUserId { get; set; }
    public string? ManagerLicenceUserId { get; set; }
    public string? GeneralManagerUserId { get; set; }
    public bool? IsFinalOrders { get; set; }
    public int? FkCityId { get; set; }
    public int? FkRegionId { get; set; }
    public int? FkLocationId { get; set; }
    public int? FkLinkedAccountId { get; set; }
    public string? FkCurrentAssigneeUserId { get; set; }
    public long? LicenceNumber { get; set; }
}
