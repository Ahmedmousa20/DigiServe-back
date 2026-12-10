using core.Models.Accounts.ProfessionalScientificHealthAssociations.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByRequestNumber;

public sealed record GetProfessionalScientificHealthAssociationByRequestNumberQuery(string RequestNumber)
    : IRequest<ApiResponse<ReadProfessionalScientificHealthAssociationModel>>;
