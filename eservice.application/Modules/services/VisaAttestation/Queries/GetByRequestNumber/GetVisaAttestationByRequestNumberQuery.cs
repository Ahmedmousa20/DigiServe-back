using core.Models.Services.VisaAttestation.ReadModels;
using MediatR;

namespace services.Modules.services.VisaAttestation.Queries.GetByRequestNumber;

public record GetVisaAttestationByRequestNumberQuery(string RequestNumber, int FkServiceId, bool IsCreate)
    : IRequest<VisaAttestationReadModel>;
