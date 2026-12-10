using AutoMapper;
using core.Models.Auth;
using infra.Repository.Modules.Authentication.Role;
using infra.UserContext;
using MediatR;

namespace services.Modules.Authentication.Queries.GetRolesByIds;

public class GetRolesByIdsHandler(IUserContext userContext, IRoleRepository roleRepository, IMapper mapper)
    : IRequestHandler<GetRolesByIdsQuery, List<AuthRole>>
{
    public async Task<List<AuthRole>> Handle(GetRolesByIdsQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<core.Models.Auth.AuthRole> roles = await roleRepository.GetRolesByIdsAsync(
            request.ids,
            cancellationToken
        );

        return roles.ToList();
    }
}
