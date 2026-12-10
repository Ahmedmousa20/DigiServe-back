using infra.Repository.Modules.Authentication.User;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Services.JwtSetting;

namespace services.Modules.Authentication.Commands.Logout;

public sealed class LogoutHandler(
    ITokenService tokenService,
    IUserRepository userRepository,
    IUnitOfWork unitOfWork,
    IUserContext userContext
) : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdForLogoutAsync(
            userContext.UserId.Value,
            cancellationToken
        );
        user.Security.LastLogoutDate = DateTime.Now;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        tokenService.ClearAuthCookies(default);
    }
}
