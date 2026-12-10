using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByRequestNumber;

public sealed record GetCapabilitiesHeadquarterByRequestNumberQuery(string RequestNumber)
    : IRequest<ApiResponse<ReadCapabilitiesHeadquarterModel>>;
