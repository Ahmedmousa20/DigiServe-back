namespace core.Models.Services.VisaAttestation.ReadModels;

public class VisaAttestationBaseRequestReadModel
{
    public string? ApplicationNumber { get; set; }
    public string? RequestNumber { get; set; }
    public string? ServiceTypeAr { get; set; }
    public string ServiceTypeEn { get; set; }
    public string? UnifiedNumber { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public DateTime? IssueDateGregorian { get; set; }
    public DateTime? DueDateGregorian { get; set; }
}
