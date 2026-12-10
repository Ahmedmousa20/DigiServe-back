using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetProfileById;

public sealed record GetCapabilitiesHeadquarterProfileByIdQuery(int Id)
    : IRequest<ApiResponse<ReadCapabilitiesHeadquarterAccountDetailsModel>>;
