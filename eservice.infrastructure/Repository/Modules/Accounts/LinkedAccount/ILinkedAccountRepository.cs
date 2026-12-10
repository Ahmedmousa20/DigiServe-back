using core.Entities.Accounts;
using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.LinkedAccounts;
using core.Models.Orders;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Orders;

public interface ILinkedAccountRepository : IGenericRepository<LinkedAccount>
{
    Task<LinkedAccount> GetLinkedAccountAsync(string userId, int LinkedAccountId, CancellationToken cancellationToken);
    Task<int> GetLastLinkedAccountNumberAsync(CancellationToken cancellationToken = default);
    Task<LinkedAcccountUserProfile> GetLinkedAccountUserProfile(
        int linkedAccountUserProfileId,
        CancellationToken cancellationToken
    );

    Task<LinkedAccount> LoadUserProfileAsync(
        string userId,
        string unionNumber,
        CancellationToken cancellationToken = default
    );

    Task<LinkedAccount> LoadLinkedAccountByUserIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    );

    Task<PaginatedResult<LinkedAccountExternalUsers>> GetLinkedAccountExternalUsersAsync(
        LinkedAccountExternalUsersFilterParams filterParams,
        PagingAndSortingParams pagingParams,
        CancellationToken cancellationToken
    );

    Task<PaginatedResult<AdminLinkedAccount>> GetAdminLinkedAccountsAsync(
        AdminLinkedAccountFilterParams filterParams,
        PagingAndSortingParams pagingParams,
        CancellationToken cancellationToken
    );

    Task<LinkedAccount> GetWithEntityByIdAsync(int linkedAccountId, CancellationToken cancellationToken = default);

    Task<int> GetCountLinkedAccount(int fkUserId, CancellationToken cancellationToken);
    Task<string> GetLastLinkedAccountRequestNumberAsync(
        int entityTypeId,
        EntityTypesEnum entityTypeEnum,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Issues the next linked-account request number (e.g. <c>UP2026-70001</c>) safely under concurrent registrations.
    /// The prefix is shared by every entity type, so they all draw from one sequence per year.
    /// <para>
    /// Must be called inside the caller's open transaction: it holds a prefix/year lock until that transaction ends,
    /// so a second registration waits until the first one's row is committed and then sees it.
    /// </para>
    /// </summary>
    Task<string> NextLinkedAccountRequestNumberAsync(
        EntityTypesEnum entityType,
        CancellationToken cancellationToken = default
    );

    Task<LinkedAccount?> GetProfileLinkedAccountAsync(int linkedAccountId, CancellationToken cancellationToken);

    Task<int> GetEntityTypeForLinkedAccountAsync(int linkedAccount, CancellationToken cancellationToken = default);

    Task<bool> IsLinkedAccountActiveAsync(int Id, CancellationToken cancellationToken = default);

    Task<List<LinkedAccount>> LoadLinkedAccountExcludeSepcificLinkedAccountAsync(
        int linkedAccountId,
        int userProfileId,
        CancellationToken cancellationToken = default
    );
}
