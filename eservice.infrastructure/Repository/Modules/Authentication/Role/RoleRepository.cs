using core.Models.Auth;
using Core.Models.Auth;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using UserProfileEntity = Core.Entities.Auth.UserProfile;

namespace infra.Repository.Modules.Authentication.Role;

public sealed class RoleRepository : GenericRepository<ApplicationRole>, IRoleRepository
{
    public RoleRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IEnumerable<AuthRole>> GetRolesByNamesAsync(
        IEnumerable<string> roleNames,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<ApplicationRole>()
            .Where(x => roleNames.Contains(x.Name))
            .Select(r => new AuthRole()
            {
                Id = r.Id,
                RoleName = r.RoleName,
                RoleNameAr = r.RoleNameAr,
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AuthRole>> GetRolesByIdsAsync(
        IEnumerable<string> roleIds,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .Set<ApplicationRole>()
            .Where(x => roleIds.Contains(x.Id))
            .Select(r => new AuthRole()
            {
                Id = r.Id,
                RoleName = r.RoleName,
                RoleNameAr = r.RoleNameAr,
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<(
        ApplicationUser User,
        UserProfileEntity UserProfile,
        List<ApplicationRole> Roles
    )> GetRolesByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        var result = await context
            .UserRoles.Where(ur => ur.UserId == userId)
            .Join(context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => new { ur.UserId, Role = r })
            .Join(
                context.Users.Include(u => u.Profile),
                x => x.UserId,
                u => u.Id,
                (x, u) =>
                    new
                    {
                        User = u,
                        u.Profile,
                        x.Role,
                    }
            )
            .GroupBy(x => new { x.User, x.Profile })
            .Select(g => new
            {
                g.Key.User,
                g.Key.Profile,
                Roles = g.Select(x => x.Role).ToList(),
            })
            .FirstAsync(cancellationToken);

        return (result.User, result.Profile, result.Roles);
    }
}
