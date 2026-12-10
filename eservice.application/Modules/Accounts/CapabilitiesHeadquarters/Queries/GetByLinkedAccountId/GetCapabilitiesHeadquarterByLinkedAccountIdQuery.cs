using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByLinkedAccountId;

public sealed record GetCapabilitiesHeadquarterByLinkedAccountIdQuery(int LinkedAccountId)
    : IRequest<ApiResponse<ReadCapabilitiesHeadquarterModel>>;
