using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.LinkedAccounts.Queries.FetchTourismBasicData;

public sealed record FetchTourismBasicDataQuery(string UnionNumber)
    : IRequest<ApiResponse<FetchTourismBasicDataResult>>;
