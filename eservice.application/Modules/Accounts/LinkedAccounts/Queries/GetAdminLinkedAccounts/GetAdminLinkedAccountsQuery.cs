using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.LinkedAccounts;
using core.Models.Orders;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetAdminLinkedAccounts;

/// <summary>
/// Query to retrieve the paginated admin list of linked accounts with optional filtering and sorting.
/// </summary>
public record GetAdminLinkedAccountsQuery(
    PagingAndSortingParams PagingAndSortingParams,
    AdminLinkedAccountFilterParams? Filter = null
) : IRequest<PaginatedResult<AdminLinkedAccount>>;
