using core.Models.Services.Cancellation.ReadModels;
using MediatR;

namespace services.Modules.services.VisaAttestation.Queries.GetByRequestNumber;

public record GetVisaAttestationDetailsByRequestNumberQuery(string RequestNumber, int FkServiceId)
    : IRequest<VisaAttestationDetailsModel>;
