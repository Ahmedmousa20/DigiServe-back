namespace core.Models.Services.VisaAttestation.ReadModels;

public class VisaAttestationPaginatedModel
{
    public string? ApplicationNumber { get; set; }
    public DateTime? CreationDate { get; set; }
    public string? EntityAr { get; set; }
    public string? EntityEn { get; set; }
    public string? ParentApplicationNumber { get; set; }
    public string? ShortName { get; set; }
    public string? ServiceNameAr { get; set; }
    public string? ServiceNameEn { get; set; }
    public DateTime? ParentIssueDateGregorian { get; set; }
    public string? StatusNameAr { get; set; }
    public string? StatusNameEn { get; set; }
    public string? EmployeeNameAr { get; set; }
    public string? EmployeeNameEn { get; set; }
    public string? RequestNumber { get; set; }
    public int? FkStatusId { get; set; }
    public int? FkServiceId { get; set; }
    public string? FkCurrentAssigneeUserId { get; set; }
    public bool Visible { get; set; }
}
