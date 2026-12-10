using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using core.Extensions;
using FluentValidation;
using infra.UserContext;
using services.Modules.Authentication.Commands.RefreshToken;
using Services.Error;
using Services.JwtSetting;

namespace services.Validation.Authentication;

public class RefreshTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator(IUserContext userContext, ITokenService tokenService)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x)
            .Must(x => userContext.RefreshToken.Value.HasValue())
            .WithMessage(ErrorMessages.NoRefreshTokenFound);
        RuleFor(x => x)
            .Must(x => userContext.RefreshToken.Value.HasValue())
            .WithMessage(ErrorMessages.NoRefreshTokenFound);

        RuleFor(x => x)
            .Must(x =>
            {
                var principal = tokenService.GetPrincipalFromExpiredToken(
                    userContext.RefreshToken.Value
                );

                if (principal is null)
                    return false;

                var tokenJti = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);
                if (tokenJti != userContext.RefreshJti.Value)
                    return false;

                var userId = principal.FindFirstValue("uid");
                var tokenStamp = principal.FindFirstValue("stamp");

                if (!userId.HasValue() || !tokenStamp.HasValue())
                    return false;

                return principal is not null;
            })
            .WithMessage(ErrorMessages.InvalidRefreshToken);
    }
}
