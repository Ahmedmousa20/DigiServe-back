using core.Models.Auth;
using Core.SharedModels.Response;
using infra.Repository.Modules.Authentication.User;
using MediatR;

namespace services.Modules.Authentication.Queries.ListEmployees;

internal sealed class ListEmployeesHandler(IUserRepository userRepository)
    : IRequestHandler<ListEmployeesQuery, PaginatedResult<ListEmployeesResultModel>>
{
    public async Task<PaginatedResult<ListEmployeesResultModel>> Handle(
        ListEmployeesQuery request,
        CancellationToken cancellationToken
    )
    {
        var result = await userRepository.ListEmployeesAsync(request.Filter, cancellationToken);
        return new PaginatedResult<ListEmployeesResultModel>() { List = result.Employees };
    }
}
