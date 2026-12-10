using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.CapabilitiesHeadquarters;
using core.Models.Accounts.CapabilitiesHeadquarters.ReadModels;
using MediatR;

namespace services.Modules.Accounts.CapabilitiesHeadquarters.Queries.PaginateCapabilitiesHeadquarters;

public sealed record ListCapabilitiesHeadquartersQuery(
    PagingAndSortingParams PagingAndSortingParams,
    CapabilitiesHeadquarterFilterParams CapabilitiesHeadquarterFilterParams
) : IRequest<IEnumerable<ListCapabilitiesHeadquartersModel>>;
