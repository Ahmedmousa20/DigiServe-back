using core.FilterParamsModels.Auth;
using core.Models.Login;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using MediatR;

namespace services.Modules.Authentication.Queries.ListInternalUsers;

public sealed record ListInternalUsersQuery(
    PagingAndSortingParams Paging,
    InternalUserProfileFilterParams Filter
) : IRequest<PaginatedResult<InternalUserProfileModel>>;
