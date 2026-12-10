using core.Models.Accounts.Governmentals;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.Governmentals.Queries.GetByLinkedAccountId;

public sealed record GetGovernmentalByLinkedAccountIdQuery(int LinkedAccountId)
    : IRequest<ApiResponse<ReadGovernmentalModel>>;
