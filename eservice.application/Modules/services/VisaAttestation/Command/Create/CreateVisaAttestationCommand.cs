using core.Models.Services;
using core.Models.Services.VisaAttestation.WriteModels;
using MediatR;

namespace services.Modules.services.VisaAttestation.Command.Create;

public sealed record CreateVisaAttestationCommand(CreateVisaAttestationModel Model)
    : IRequest<ApplicationRequestResponseModel>;
