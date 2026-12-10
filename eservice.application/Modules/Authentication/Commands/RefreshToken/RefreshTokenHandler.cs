using System.Security.Claims;
using Core.Models.Auth;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Services.Error;
using Services.JwtSetting;

namespace services.Modules.Authentication.Commands.RefreshToken;

public sealed class RefreshTokenHandler(
    IUserContext userContext,
    ITokenService tokenService,
    IUserRepository userRepository,
    UserManager<ApplicationUser> userManager,
    ILinkedAccountRepository linkedAccountRepository
) : IRequestHandler<RefreshTokenCommand, RefreshTokenResult>
{
    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var principal = tokenService.GetPrincipalFromExpiredToken(userContext.RefreshToken.Value);
        var userId = principal.FindFirstValue("uid");
        var tokenStamp = principal.FindFirstValue("stamp");
        var user = await userRepository.GetByIdAsyncForStringKeys(userId);
        var linkedAccountId = request.LinkedAccount != 0 ? request.LinkedAccount : userContext.LinkedAccountId.Value;
        var linkedAccount = await linkedAccountRepository.LoadLinkedAccountByUserIdAsync(
            linkedAccountId,
            cancellationToken
        );

        if (user == null)
        {
            return new RefreshTokenResult
            {
                Success = false,
                ErrorMessageKey = ErrorMessages.InvalidRefreshToken,
                ErrorMessage = "User not found",
            };
        }

        var currentStamp = user.SecurityStamp ?? string.Empty;
        if (tokenStamp != currentStamp)
        {
            return new RefreshTokenResult
            {
                Success = false,
                ErrorMessageKey = ErrorMessages.RefreshTokenExpired,
                ErrorMessage = "Token invalid/expired due to security change",
            };
        }

        var newJti = Guid.NewGuid().ToString();
        var newRefreshToken = await tokenService.CreateRefreshToken(
            newJti,
            user,
            linkedAccount?.Id ?? 0,
            linkedAccount?.Company?.Id ?? 0
        );
        var newAccessToken = await tokenService.CreateAccessTokenAsync(
            user,
            linkedAccount: linkedAccount?.Id ?? 0,
            companyId: linkedAccount?.Company?.Id ?? 0,
            ct: cancellationToken
        );
        var newUserDataToken = await tokenService.CreateUserDataTokenAsync(
            user,
            linkedAccount?.Id ?? 0,
            linkedAccount?.Company?.Id ?? 0,
            cancellationToken
        );
        tokenService.SetAuthCookies(newAccessToken, newRefreshToken, newJti, newUserDataToken);
        return new RefreshTokenResult { Success = true, NewAccessToken = newAccessToken };
    }
}
