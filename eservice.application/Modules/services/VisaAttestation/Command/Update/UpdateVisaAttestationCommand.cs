using core.Models.Services;
using core.Models.Services.VisaAttestation.WriteModels;
using MediatR;

namespace services.Modules.services.VisaAttestation.Command.Update;

public sealed record UpdateVisaAttestationCommand(CreateVisaAttestationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
