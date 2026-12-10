using AutoMapper;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.User;
using MediatR;

namespace services.Modules.Authentication.Query;

public class GetUsersByRoleIdHandler(IUserRepository useRepo, IMapper mapper)
    : IRequestHandler<GetUserByRoleIdQuery, IEnumerable<ApplicationUser>>
{
    public async Task<IEnumerable<ApplicationUser>> Handle(
        GetUserByRoleIdQuery request,
        CancellationToken cancellationToken
    )
    {
        var data = await useRepo.GetUsersByRoleId(request.RoleId, cancellationToken);
        var dto = mapper.Map<IEnumerable<ApplicationUser>>(data);
        return dto;
    }
}
