using AutoMapper;
using Core.Entities.Auth;
using Core.Models.Login;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using MediatR;

namespace services.Modules.Authentication.Queries.GetUserByUpnOrSam;
internal sealed class GetUserByUpnOrSamHandler(
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IMapper mapper
) : IRequestHandler<GetUserByUpnOrSamQuery, UserProfileModel>
{
    public async Task<UserProfileModel> Handle(GetUserByUpnOrSamQuery request, CancellationToken ct)
    {
        UserProfile userProfile = await userProfileRepository.GetUserByAdSidAsync(request.upnOrSam, ct);

        UserProfileModel model = mapper.Map<UserProfileModel>(userProfile);

        return model;
    }
}
