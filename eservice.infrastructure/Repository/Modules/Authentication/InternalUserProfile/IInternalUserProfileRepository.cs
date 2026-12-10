using Infrastructure.Interfaces;
using internalUserProfile = core.Entities.Auth.InternalUserProfile;

namespace infra.Repository.Modules.Authentication.InternalUserProfile;

public interface IInternalUserProfileRepository : IGenericRepository<internalUserProfile>
{
    Task<internalUserProfile> LoadInternalUserProfileAsync(
        string userId,
        CancellationToken cancellationToken = default
    );
}
