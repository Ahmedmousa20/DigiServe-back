using core.Entities.services;
using core.Models.Services.VisaAttestation.ReadModels;

namespace core.Models.Services.Cancellation.ReadModels;

public sealed record VisaAttestationDetailsModel(
    VisaAttestationDetailsReadModel VisaAttestationReadModel,
    ApplicationInboxRequest? ParentInbox,
    ApplicationInboxRequest? Inbox,
    object? BaseRequest
);
