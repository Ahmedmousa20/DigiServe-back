using AutoMapper;
using Core.Models.Login;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using MediatR;
using Core.Entities.Auth;

namespace services.Modules.Authentication.Queries.GetUserByAdSid;

internal sealed class GetUserByAdSidHandler(
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IMapper mapper
) : IRequestHandler<GetUserByAdSidQuery, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(GetUserByAdSidQuery request, CancellationToken cancellationToken)
    {
        UserProfile userProfile = await userProfileRepository.GetUserByAdSidAsync(request.AdSid, cancellationToken);

        UserProfileModel model = mapper.Map<UserProfileModel>(userProfile);

        return model;
    }
}

