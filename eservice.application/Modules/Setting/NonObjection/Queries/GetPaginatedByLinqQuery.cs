using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Setting.NonObjection.Queries;

public record GetPaginatedByLinqQuery(
    PagingAndSortingParams PagingAndSortingParams,
    NonObjectionFilterParam? Filter = null
) : IRequest<PaginatedResult<NonObjectionModel>>;
