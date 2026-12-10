using core.Models.Orders;
using Core.SharedModels.Response;
using infra.Repository.Modules.Orders;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetAdminLinkedAccounts;

public class GetAdminLinkedAccountsHandler(ILinkedAccountRepository repository)
    : IRequestHandler<GetAdminLinkedAccountsQuery, PaginatedResult<AdminLinkedAccount>>
{
    public async Task<PaginatedResult<AdminLinkedAccount>> Handle(
        GetAdminLinkedAccountsQuery request,
        CancellationToken cancellationToken
    )
    {
        return await repository.GetAdminLinkedAccountsAsync(
            request.Filter,
            request.PagingAndSortingParams,
            cancellationToken
        );
    }
}
