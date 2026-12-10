using core.Models.Orders;
using Core.SharedModels.Response;
using infra.Repository.Modules.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountExternalUsers;

public class GetLinkedAccountExternalUsersHandler(ILinkedAccountRepository repository)
    : IRequestHandler<GetLinkedAccountExternalUsersQuery, PaginatedResult<LinkedAccountExternalUsers>>
{
    public async Task<PaginatedResult<LinkedAccountExternalUsers>> Handle(
        GetLinkedAccountExternalUsersQuery request,
        CancellationToken cancellationToken
    )
    {
        return await repository.GetLinkedAccountExternalUsersAsync(
            request.Filter,
            request.PagingAndSortingParams,
            cancellationToken
        );
    }
}
