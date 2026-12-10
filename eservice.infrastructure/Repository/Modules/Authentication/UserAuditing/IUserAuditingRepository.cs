using Infrastructure.Interfaces;
using UserAuditingEntity = Core.Entities.Auth.UserAuditing;

namespace infra.Repository.Modules.Authentication.UserAuditing;

public interface IUserAuditingRepository : IGenericRepository<UserAuditingEntity>
{
    Task<UserAuditingEntity> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default
    );
}
