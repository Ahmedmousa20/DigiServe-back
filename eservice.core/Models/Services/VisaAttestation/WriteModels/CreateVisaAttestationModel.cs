namespace core.Models.Services.VisaAttestation.WriteModels;

public record CreateVisaAttestationModel(
    int Id,
    VisaAttestationModel VisaAttestationModel,
    VisaAttestationRequestApprovalModel VisaAttestationRequestApprovalModel
) : IModelMarker;
