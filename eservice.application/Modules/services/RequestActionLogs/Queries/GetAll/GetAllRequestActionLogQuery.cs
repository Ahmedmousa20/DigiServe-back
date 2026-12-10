using Core.FilterParamsModels;
using core.FilterParamsModels.Services.RequestActionLogs;
using core.Models.Services.RequestActionLogs;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.services.RequestActionLogs.Queries.GetAll;

public sealed record GetAllRequestActionLogQuery(
    PagingAndSortingParams PaginationParams,
    RequestActionLogFilterParams FilterParams
) : IRequest<PaginatedResult<RequestActionLogModel>>;
