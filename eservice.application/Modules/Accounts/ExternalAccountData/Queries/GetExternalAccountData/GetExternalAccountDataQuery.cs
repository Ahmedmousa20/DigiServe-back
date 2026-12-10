using core.FilterParamsModels.Accounts.ExternalAccountData;
using Core.FilterParamsModels;
using core.Models.Accounts.ExternalAccountData;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.ExternalAccountData.Queries.GetExternalAccountData;

public sealed record GetExternalAccountDataQuery(
    PagingAndSortingParams PaginationParams,
    ExternalAccountDataFilterParams FilterParams
) : IRequest<PaginatedResult<ExternalAccountDataModel>>;
