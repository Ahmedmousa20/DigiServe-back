using core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;
using core.Models.Services;
using MediatR;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Commands.Create;

public sealed record RegisterProfessionalScientificHealthAssociationCommand(
    WriteProfessionalScientificHealthAssociationDataModel Model
) : IRequest<ApplicationRequestResponseModel>;
