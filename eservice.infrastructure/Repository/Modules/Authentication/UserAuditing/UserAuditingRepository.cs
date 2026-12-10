using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using UserAuditingEntity = Core.Entities.Auth.UserAuditing;

namespace infra.Repository.Modules.Authentication.UserAuditing;

public sealed class UserAuditingRepository
    : GenericRepository<UserAuditingEntity>,
        IUserAuditingRepository
{
    public UserAuditingRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<UserAuditingEntity?> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<UserAuditingEntity>()
            .FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
}
