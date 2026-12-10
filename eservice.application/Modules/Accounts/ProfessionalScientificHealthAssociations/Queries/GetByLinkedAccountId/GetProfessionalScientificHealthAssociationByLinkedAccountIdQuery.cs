using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByLinkedAccountId;

public sealed record GetProfessionalScientificHealthAssociationByLinkedAccountIdQuery(int LinkedAccountId)
    : IRequest<ApiResponse<ReadProfessionalScientificHealthAssociationModel>>;
