using AutoMapper;
using Core.Models.Auth;
using core.Models.Orders;
using infra.Repository.Modules.Authentication.User;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using MediatR;
using services.Modules.Accounts.LinkedAccounts.Commands.RefreshLinkedAccount;
using services.Modules.Authentication.Commands.RefreshToken;

namespace services.Modules.Accounts.Commands.RefreshLinkedAccount;

internal sealed class RefreshLinkedAccountHandler(
    ILinkedAccountRepository linkedAccountRepository,
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IMapper mapper,
    IUserContext userContext,
    IMediator mediator
) : IRequestHandler<RefreshLinkedAccountCommand, AuthModel>
{
    public async Task<AuthModel> Handle(RefreshLinkedAccountCommand request, CancellationToken cancellationToken)
    {
        var userProfile = await userProfileRepository.LoadLinkedAccountAsync(
            userContext.UserId.Value,
            cancellationToken
        );
        await mediator.Send(new RefreshTokenCommand(request.LinkedAccountId), cancellationToken);

        return new AuthModel
        {
            CurrentLinkedAccount = mapper.Map<LinkedAccountModel>(
                userProfile.LinkedAccounts.FirstOrDefault(x => x.Id == request.LinkedAccountId)
            ),
            LinkedAccounts = mapper.Map<List<LinkedAccountModel>>(
                userProfile.LinkedAccounts.Where(x => x.Id != request.LinkedAccountId)
            ),
        };
    }
}
