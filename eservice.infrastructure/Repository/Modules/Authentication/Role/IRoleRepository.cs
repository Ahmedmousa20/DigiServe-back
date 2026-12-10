using core.Models.Auth;
using Core.Models.Auth;
using Infrastructure.Interfaces;
using UserProfileEntity = Core.Entities.Auth.UserProfile;

namespace infra.Repository.Modules.Authentication.Role;

public interface IRoleRepository : IGenericRepository<ApplicationRole>
{
    Task<IEnumerable<AuthRole>> GetRolesByNamesAsync(
        IEnumerable<string> roleIds,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<AuthRole>> GetRolesByIdsAsync(
        IEnumerable<string> roleIds,
        CancellationToken cancellationToken = default
    );
    Task<(ApplicationUser User, UserProfileEntity UserProfile, List<ApplicationRole> Roles)> GetRolesByUserIdAsync(
        string userId,
        CancellationToken cancellationToken = default
    );
}
