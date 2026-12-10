using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Authentication.InternalUserProfile;

public class InternalUserProfileRepository
    : GenericRepository<core.Entities.Auth.InternalUserProfile>,
        IInternalUserProfileRepository
{
    public InternalUserProfileRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<core.Entities.Auth.InternalUserProfile> LoadInternalUserProfileAsync(
        string userId,
        CancellationToken cancellationToken = default
    ) => await context.InternalUserProfile.AsNoTracking().FirstOrDefaultAsync(p => p.FkUserId == userId);
}
