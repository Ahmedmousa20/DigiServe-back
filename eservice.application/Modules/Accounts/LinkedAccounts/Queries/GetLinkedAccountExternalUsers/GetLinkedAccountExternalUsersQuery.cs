using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.LinkedAccounts;
using core.Models.Orders;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountExternalUsers;

/// <summary>
/// Query to retrieve a paginated list of LinkedAccountExternalUsers with optional filtering and sorting.
/// </summary>
public record GetLinkedAccountExternalUsersQuery(
    PagingAndSortingParams PagingAndSortingParams,
    LinkedAccountExternalUsersFilterParams? Filter = null
) : IRequest<PaginatedResult<LinkedAccountExternalUsers>>;
