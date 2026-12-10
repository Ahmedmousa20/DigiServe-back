using Core.FilterParamsModels;
using core.FilterParamsModels.services;
using core.Models.services;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.services.ApplicationInboxRequests.Queries.GetLocationRequestsByLocationId;

public sealed record GetLocationRequestsByLocationIdQuery(
    int LocationId,
    LocationRequestsFilterParams Filter,
    PagingAndSortingParams Paging
) : IRequest<PaginatedResult<LocationRequestModel>>;
