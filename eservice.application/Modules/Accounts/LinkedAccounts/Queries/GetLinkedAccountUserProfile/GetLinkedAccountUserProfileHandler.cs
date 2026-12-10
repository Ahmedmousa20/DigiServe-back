using AutoMapper;
using core.Models.Orders;
using infra.Repository.Modules.Orders;
using infra.UserContext;
using MediatR;

namespace services.Modules.Accounts.LinkedAccount.Queries.GetLinkedAccountUserProfile;

public class GetLinkedAccountUserProfileHandler(
    IUserContext userContext,
    ILinkedAccountRepository linkedAccountRepository,
    IMapper mapper
) : IRequestHandler<GetLinkedAccountUserProfileQuery, LinkedAcccountUserProfile>
{
    public async Task<LinkedAcccountUserProfile> Handle(
        GetLinkedAccountUserProfileQuery request,
        CancellationToken cancellationToken
    )
    {
        var linkedAccountUserProfile = await linkedAccountRepository.GetLinkedAccountUserProfile(
            request.LinkedAccountUserProfileId,
            cancellationToken
        );
        return mapper.Map<LinkedAcccountUserProfile>(linkedAccountUserProfile);
    }
}
