using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.Halls;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using MediatR;

namespace services.Modules.Accounts.Halls.Queries.Paginate;

public sealed record ListHallsQuery(PagingAndSortingParams PagingAndSortingParams, HallFilterParams HallFilterParams)
    : IRequest<IEnumerable<HallModel>>;
