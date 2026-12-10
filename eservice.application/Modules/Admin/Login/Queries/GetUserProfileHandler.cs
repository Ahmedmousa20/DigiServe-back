using AutoMapper;
using Core.Models.Auth;
using Core.Models.Login;
using core.Models.Orders;
using infra.Repository.Modules.Authentication.Role;
using infra.Repository.Modules.Authentication.User;
using infra.UserContext;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace services.Modules.Admin.Login.Queries;

internal sealed class GetUserProfileHandler(
    IUserRepository userRepository,
    IUserContext userContext,
    IMapper mapper,
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    IRoleRepository roleRepository
) : IRequestHandler<GetUserProfileQuery, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetProfileByIdAsync(userContext.UserId.Value, cancellationToken);
        var roleNames = await userManager.GetRolesAsync(user);
        var roles = await roleRepository.FindByConditionAsync(x => roleNames.Contains(x.Name));
        var model = mapper.Map<UserProfileModel>(user);
        mapper.Map(user.Profile, model);
        model.LinkedAccounts = mapper.Map<List<LinkedAccountModel>>(user.Profile.LinkedAccounts);
        model.Roles = mapper.Map<List<RoleModel>>(roles);
        model.Email = user.Email;
        return model;
    }
}
