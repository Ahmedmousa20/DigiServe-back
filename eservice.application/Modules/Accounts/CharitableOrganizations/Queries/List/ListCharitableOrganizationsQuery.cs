using core.Models.Accounts.CharitableOrganizations.ReadModels;
using Core.FilterParamsModels;
using MediatR;

namespace services.Modules.Accounts.CharitableOrganizations.Queries.List;

public sealed record ListCharitableOrganizationsQuery(
    PagingAndSortingParams PagingAndSortingParams,
    BaseFilterParams charitableOrganizationsFilterParams
) : IRequest<IEnumerable<ListCharitableOrganizationsModel>>;
