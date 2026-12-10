using core.Models.Services.VisaAttestation.WriteModels;

namespace core.Models.Services.VisaAttestation.ReadModels;

public class VisaAttestationReadModel : IModelMarker
{
    public VisaAttestationModel VisaAttestationModel { get; set; }
    public VisaAttestationRequestApprovalModel VisaAttestationRequestApprovalModel { get; set; }
    public VisaAttestationBaseRequestReadModel BaseRequest { get; set; }
}
