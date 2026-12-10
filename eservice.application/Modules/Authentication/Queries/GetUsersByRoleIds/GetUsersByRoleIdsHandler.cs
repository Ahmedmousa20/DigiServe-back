using AutoMapper;
using Core.Models.Login;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using MediatR;

namespace services.Modules.Authentication.Queries.GetUsersByRoleIds;

public class GetUsersByRoleIdsHandler(
    IUserContext userContext,
    IUserProfileRepository userProfileRepository,
    IMapper mapper
) : IRequestHandler<GetUsersByRoleIdsQuery, List<UserProfileModel>>
{
    public async Task<List<UserProfileModel>> Handle(
        GetUsersByRoleIdsQuery request,
        CancellationToken cancellationToken
    )
    {
        var userProfiles = await userProfileRepository.GetUsersByRoleIds(request.RoleIds);

        if (userProfiles is null || userProfiles.Count == 0)
            return [];

        // Mapping من الـ entity إلى الـ model
        var result = mapper.Map<List<UserProfileModel>>(userProfiles);
        return result;
    }
}
