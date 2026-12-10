using core.Models.Login;
using Core.SharedModels.Response;
using infra.Repository.Modules.Authentication.User;
using MediatR;

namespace services.Modules.Authentication.Queries.ListInternalUsers;

internal sealed class ListInternalUsersHandler(IUserRepository userRepository)
    : IRequestHandler<ListInternalUsersQuery, PaginatedResult<InternalUserProfileModel>>
{
    public Task<PaginatedResult<InternalUserProfileModel>> Handle(
        ListInternalUsersQuery request,
        CancellationToken cancellationToken
    ) => userRepository.ListInternalUsersAsync(request.Paging, request.Filter, cancellationToken);
}
