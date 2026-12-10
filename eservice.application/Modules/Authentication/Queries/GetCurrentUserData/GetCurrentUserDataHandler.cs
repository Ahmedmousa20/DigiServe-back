using Core.Models.Auth;
using infra.UserContext;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Services.JwtSetting;

namespace services.Modules.Authentication.Queries.GetCurrentUserData;

internal sealed class GetCurrentUserDataHandler(
    IUserContext userContext,
    UserManager<ApplicationUser> userManager,
    ITokenService tokenService
) : IRequestHandler<GetCurrentUserDataQuery, UserDataModel?>
{
    public async Task<UserDataModel?> Handle(GetCurrentUserDataQuery request, CancellationToken cancellationToken)
    {
        var (isAuthenticated, userId) = userContext.UserId;
        if (!isAuthenticated)
            return null;

        var user = await userManager.FindByIdAsync(userId);
        return user is null ? null : await tokenService.GetUserDataAsync(user, cancellationToken);
    }
}
