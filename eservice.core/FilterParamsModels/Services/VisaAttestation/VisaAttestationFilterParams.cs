using Core.FilterParamsModels;

namespace core.FilterParamsModels.Services.VisaAttestation;

public class VisaAttestationFilterParams : BaseFilterParams
{
    public override string Schema => "Services";

    public string? ApplicationNumber { get; set; }
    public DateTime? CreationDateFrom { get; set; }
    public DateTime? CreationDateTo { get; set; }
    public int? EntityTypeId { get; set; }
    public int? FKServiceId { get; set; }
    public DateTime? IssueDateGregorianFrom { get; set; }
    public DateTime? DueDateGregorianTo { get; set; }
    public int? FKStatusId { get; set; }
    public string? EmployeeUserId { get; set; }
    public int[]? ApplicantUnderProcessingStatusIds { get; set; }
    public bool? Visible { get; set; }
}
