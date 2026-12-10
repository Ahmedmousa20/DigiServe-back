using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Authentication;

public sealed class UserSecurityRepository
    : GenericRepository<UserSecurity>,
        IUserSecurityRepository
{
    public UserSecurityRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<UserSecurity> GetByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default
    ) => context.Set<UserSecurity>().FirstAsync(x => x.UserId == userId, cancellationToken);
}
