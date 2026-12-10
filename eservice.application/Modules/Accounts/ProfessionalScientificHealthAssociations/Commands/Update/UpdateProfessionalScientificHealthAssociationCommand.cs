using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Commands.Update;

public sealed record UpdateProfessionalScientificHealthAssociationCommand(
    int LinkedAccountId,
    WriteProfessionalScientificHealthAssociationDataModel Model
) : IRequest<ApiResponse<ReadProfessionalScientificHealthAssociationModel>>;
