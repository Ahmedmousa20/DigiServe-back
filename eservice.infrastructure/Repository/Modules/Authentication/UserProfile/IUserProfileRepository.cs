using core.FilterParamsModels.Accounts.ExternalAccountData;
using Core.FilterParamsModels;
using core.Models.Accounts.ExternalAccountData;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;
using UserProfileEntity = Core.Entities.Auth.UserProfile;

namespace infra.Repository.Modules.Authentication.UserProfile;

public interface IUserProfileRepository : IGenericRepository<UserProfileEntity>
{
    Task<UserProfileEntity> LoadUserProfileAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserProfileEntity> LoadUserProfileForLoginAsync(string userId, CancellationToken cancellationToken = default);
    Task<UserProfileEntity> GetUserProfileAsync(int id, CancellationToken cancellationToken = default);
    Task<UserProfileEntity> GetUserProfileByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserProfileEntity> LoadLinkedAccountAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the provisioned (and active) application user profile by **Active Directory SID**.
    /// Use this to gate Windows-authenticated users against your DB.
    /// </summary>
    /// <param name="adSid">
    /// Windows/AD SID (e.g., "S-1-5-21-...-1234"). Trimmed; compared case-insensitively.
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// The matching <see cref="UserProfileEntity"/> (joined via UserProfile.FkUserId → ApplicationUser.Id)
    /// where <c>ApplicationUser.AdSid == adSid</c> and <c>ApplicationUser.IsActive == true</c>, or <c>null</c>.
    /// </returns>
    /// <remarks>
    /// Recommended: nonclustered index on <c>ApplicationUser.AdSid</c>. Validate obvious SID format if desired.
    /// </remarks>
    public Task<UserProfileEntity> GetUserByAdSidAsync(string adSid, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the provisioned (and active) application user profile by **UPN** (e.g., user@corp.local)
    /// or **SAM** (e.g., DOMAIN\user). Use when a SID claim is unavailable.
    /// </summary>
    /// <param name="upnOrSam">
    /// UPN is normalized to lower-case; SAM should be stored as full DOMAIN\user. Input is trimmed; comparison is case-insensitive
    /// (also consider matching Identity’s <c>NormalizedUserName</c>).
    /// </param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// The matching <see cref="UserProfileEntity"/> where <c>ApplicationUser.Upn</c> or
    /// <c>ApplicationUser.SamAccountName</c> (or <c>NormalizedUserName</c>) equals the input and
    /// <c>ApplicationUser.IsActive == true</c>, or <c>null</c>.
    /// </returns>
    /// <remarks>
    /// Prefer <see cref="GetUserByAdSidAsync"/> when SID is available (UPN/SAM can change).
    /// Index <c>ApplicationUser.Upn</c> and <c>ApplicationUser.SamAccountName</c>.
    /// </remarks>
    public Task<UserProfileEntity> GetUserByUpnOrSamAsync(
        string upnOrSam,
        CancellationToken cancellationToken = default
    );

    Task<List<UserProfileEntity>> GetUsersByRoleIds(string[] RoleIds, CancellationToken cancellationToken = default);
    Task<string> GetUserIdByIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<(string FullNameAr, string FullNameEn)> GetUserNamesAsync(
        int userPrifileId,
        CancellationToken cancellationToken = default
    );
    Task<UserProfileEntity> GetUserProfileByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<UserProfileEntity> GetUserProfileByNationalIdAsync(
        string nationalId,
        CancellationToken cancellationToken = default
    );

    #region External account data (staff update)

    Task<PaginatedResult<ExternalAccountDataModel>> GetExternalAccountDataAsync(
        PagingAndSortingParams paginationParams,
        ExternalAccountDataFilterParams filterParams,
        CancellationToken cancellationToken = default
    );

    Task<ExternalAccountDataModel?> GetExternalAccountDataByIdAsync(
        int profileId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Loads the tracked profile with its login identity and linked accounts.
    /// </summary>
    Task<UserProfileEntity?> GetForAccountDataUpdateAsync(
        int profileId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// True when the user holds the Applicant role and no other role.
    /// </summary>
    Task<bool> IsApplicantOnlyAsync(string userId, CancellationToken cancellationToken = default);

    Task<bool> NationalIdUsedByAnotherUserAsync(
        string nationalId,
        string userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> EmailUsedByAnotherUserAsync(string email, string userId, CancellationToken cancellationToken = default);

    Task<bool> PhoneNumberUsedByAnotherUserAsync(
        string phoneNumber,
        string userId,
        CancellationToken cancellationToken = default
    );

    Task<bool> NationalityExistsAsync(int nationalityId, CancellationToken cancellationToken = default);

    #endregion
}
