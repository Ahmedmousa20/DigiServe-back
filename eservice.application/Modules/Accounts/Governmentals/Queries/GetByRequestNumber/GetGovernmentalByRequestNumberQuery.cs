using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Governmentals.Queries.GetByRequestNumber;

public sealed record GetGovernmentalByRequestNumberQuery(string RequestNumber)
    : IRequest<ApiResponse<ReadGovernmentalModel>>;
