using Core.FilterParamsModels;
using core.FilterParamsModels.Auth;
using core.Models.Auth;
using Core.Models.Auth;
using core.Models.Login;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Authentication.User;

public interface IUserRepository : IGenericRepository<ApplicationUser>
{
    Task<ApplicationUser> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByUsernameWithLinkedAccountsAsync(
        string username,
        CancellationToken cancellationToken = default
    );
    Task<ApplicationUser> GetByIdForLogoutAsync(string id, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByEmailForSendOtpAsync(string email, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByPhoneForSendOtpAsync(string phone, CancellationToken cancellationToken = default);

    Task<ApplicationUser> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetProfileByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<ApplicationUser> GetProfileForUpdateAsync(string id, CancellationToken cancellationToken = default);
    Task<IEnumerable<ApplicationUser>> GetUsersByRoleId(string RoleId, CancellationToken cancellationToken = default);

    Task<(int TotalCount, List<ListEmployeesResultModel> Employees)> ListEmployeesAsync(
        ListEmpoyeesFilter listEmpoyeesFilter,
        CancellationToken cancellationToken = default
    );
    Task<(ApplicationUser User, List<ApplicationRole> Roles)> GetUserWithRolesByIdAsync(
        string userId,
        CancellationToken cancellationToken = default
    );
    Task<PaginatedResult<InternalUserProfileModel>> ListInternalUsersAsync(
        PagingAndSortingParams paging,
        InternalUserProfileFilterParams filter,
        CancellationToken cancellationToken = default
    );
}
