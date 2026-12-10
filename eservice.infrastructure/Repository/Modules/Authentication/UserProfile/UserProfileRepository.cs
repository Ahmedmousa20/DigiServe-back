using core.Entities.Lookup;
using core.Extensions;
using core.FilterParamsModels.Accounts.ExternalAccountData;
using Core.FilterParamsModels;
using core.Models.Accounts.ExternalAccountData;
using Core.SharedModels.Response;
using infra.Utilities;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;
using UserProfileEntity = Core.Entities.Auth.UserProfile;

namespace infra.Repository.Modules.Authentication.UserProfile;

public sealed class UserProfileRepository(ApplicationDBContext context)
    : GenericRepository<UserProfileEntity>(context),
        IUserProfileRepository
{
    public async Task<UserProfileEntity> LoadUserProfileAsync(
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<UserProfileEntity>()
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Company)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Status)
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.FkUserId == userId, cancellationToken);

    public async Task<UserProfileEntity> LoadUserProfileForLoginAsync(
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<UserProfileEntity>()
            .Include(x =>
                x.LinkedAccounts.Where(x =>
                    x.StatusId == (int)LinkedAccountStatus.LinkedAccount
                    || x.StatusId == (int)LinkedAccountStatus.PendingInvoicePayment
                    || x.StatusId == (int)LinkedAccountStatus.WaitingForLinked
                    || x.StatusId == (int)LinkedAccountStatus.CanceledAccount
                    || x.StatusId == (int)LinkedAccountStatus.PendingCompletionOfRequirements
                )
            )
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Company)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Status)
            .Include(x => x.User)
            .FirstOrDefaultAsync(x => x.FkUserId == userId, cancellationToken);

    public async Task<UserProfileEntity> GetUserProfileByEmailAsync(
        string email,
        CancellationToken cancellationToken = default
    ) => await context.Set<UserProfileEntity>().FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

    public async Task<UserProfileEntity> LoadLinkedAccountAsync(
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .UserProfile.Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Company)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Status)
            .Include(x => x.User)
            .Where(x => x.FkUserId == userId)
            .FirstOrDefaultAsync(cancellationToken);

    public ApplicationDBContext GetContext() => context;

    /// <inheritdoc/>
    public async Task<UserProfileEntity?> GetUserByAdSidAsync(
        string adSid,
        CancellationToken cancellationToken = default
    )
    {
        return string.IsNullOrWhiteSpace(adSid)
            ? null
            : await (
                from p in context.UserProfile
                join u in context.Users on p.FkUserId equals u.Id
                where u.IsActive && u.AdSid == adSid
                select p
            ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<UserProfileEntity> GetUserProfileAsync(int id, CancellationToken cancellationToken = default) =>
        await context.UserProfile.Where(us => us.Id == id).FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc/>
    public async Task<UserProfileEntity?> GetUserByUpnOrSamAsync(
        string upnOrSam,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(upnOrSam))
            return null;

        var normUpn = upnOrSam.Trim().ToLowerInvariant();
        var normSam = upnOrSam.Trim().ToUpperInvariant();

        return await (
            from p in context.UserProfile
            join u in context.Users on p.FkUserId equals u.Id
            where
                u.IsActive
                && (
                    (u.Upn != null && u.Upn.Equals(normUpn, StringComparison.OrdinalIgnoreCase))
                    || (
                        u.SamAccountName != null && u.SamAccountName.Equals(normSam, StringComparison.OrdinalIgnoreCase)
                    )
                    || u.NormalizedUserName == normSam
                )
            select p
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<UserProfileEntity>> GetUsersByRoleIds(
        string[] RoleIds,
        CancellationToken cancellationToken = default
    )
    {
        if (RoleIds is null || RoleIds.Length == 0)
            return new List<UserProfileEntity>();

        var roleIdList = RoleIds.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();

        if (roleIdList.Count == 0)
            return new List<UserProfileEntity>();

        var query =
            from profile in context.UserProfile
            join userRole in context.UserRoles on profile.FkUserId equals userRole.UserId
            where roleIdList.Contains(userRole.RoleId) && profile.IsActive == true
            select profile;

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<string> GetUserIdByIdAsync(int userId, CancellationToken cancellationToken = default) =>
        context
            .UserProfile.Where(up => up.Id == userId)
            .Select(up => up.FkUserId)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<(string FullNameAr, string FullNameEn)> GetUserNamesAsync(
        int userPrifileId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await context
            .UserProfile.Where(x => x.Id == userPrifileId)
            .Select(x => new { FullNameAr = x.FullNameAr, FullNameEn = x.FullNameEn })
            .FirstOrDefaultAsync(cancellationToken);

        return (result.FullNameAr, result.FullNameEn);
    }

    public async Task<UserProfileEntity> GetUserProfileByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context
            .UserProfile.AsNoTracking()
            .Include(x => x.Nationality)
            .Include(x => x.City)
            .Include(x => x.Gender)
            .Include(x => x.EducationLevel)
            .Include(x => x.Region)
            .FirstAsync(x => x.Id == id);
    }

    public Task<UserProfileEntity> GetUserProfileByNationalIdAsync(
        string nationalId,
        CancellationToken cancellationToken = default
    ) =>
        context
            .UserProfile.Include(x => x.User)
            .ThenInclude(x => x.Auditing)
            .Include(x => x.User)
            .ThenInclude(x => x.Security)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Company)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.Status)
            .Include(x => x.LinkedAccounts)
            .ThenInclude(x => x.EntityType)
            .Where(x => x.NationalId == nationalId)
            .FirstOrDefaultAsync(cancellationToken);

    #region External account data (staff update)

    public async Task<PaginatedResult<ExternalAccountDataModel>> GetExternalAccountDataAsync(
        PagingAndSortingParams paginationParams,
        ExternalAccountDataFilterParams filterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = ExternalUserProfiles();

        if (filterParams.UserName.HasValue())
            query = query.Where(x => x.User.UserName != null && x.User.UserName.Contains(filterParams.UserName));

        if (filterParams.NationalId.HasValue())
            query = query.Where(x => x.NationalId.Contains(filterParams.NationalId));

        if (filterParams.PhoneNumber.HasValue())
            query = query.Where(x => x.PhoneNumber != null && x.PhoneNumber.Contains(filterParams.PhoneNumber));

        if (filterParams.Email.HasValue())
            query = query.Where(x => x.Email != null && x.Email.Contains(filterParams.Email));

        if (filterParams.CommercialRecord.HasValue())
            query = query.Where(x =>
                x.LinkedAccounts.Any(l =>
                    l.Company != null && l.Company.UnionNumber.Contains(filterParams.CommercialRecord)
                )
            );

        if (filterParams.RequestNumber.HasValue())
            query = query.Where(x => x.LinkedAccounts.Any(l => l.RequestNumber.Contains(filterParams.RequestNumber)));

        var totalCount = await query.CountAsync(cancellationToken);

        var result = await ToExternalAccountData(
                query
                    .OrderByDescending(x => x.Id)
                    .Paginate(paginationParams.PageNumber, paginationParams.PageSize)
            )
            .ToListAsync(cancellationToken);

        return new PaginatedResult<ExternalAccountDataModel>()
        {
            List = result,
            PaginationInfo = new PagingInfo()
            {
                CurrentPage = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalItems = totalCount,
            },
        };
    }

    public async Task<ExternalAccountDataModel?> GetExternalAccountDataByIdAsync(
        int profileId,
        CancellationToken cancellationToken = default
    ) =>
        await ToExternalAccountData(context.UserProfile.AsNoTracking().Where(x => x.Id == profileId))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<UserProfileEntity?> GetForAccountDataUpdateAsync(
        int profileId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .UserProfile.Include(x => x.User)
            .Include(x => x.LinkedAccounts)
            .FirstOrDefaultAsync(x => x.Id == profileId, cancellationToken);

    public async Task<bool> IsApplicantOnlyAsync(string userId, CancellationToken cancellationToken = default)
    {
        var roleNames = await (
            from userRole in context.UserRoles.AsNoTracking()
            join role in context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
            where userRole.UserId == userId
            select role.Name
        ).ToListAsync(cancellationToken);

        return roleNames.Count > 0 && roleNames.All(x => x == ApplicationRoleNames.Applicant);
    }

    // "Another user" is decided by user id, not by national id as registration does: here the
    // national id itself may be the value being changed.
    public async Task<bool> NationalIdUsedByAnotherUserAsync(
        string nationalId,
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .UserProfile.AsNoTracking()
            .AnyAsync(x => x.FkUserId != userId && x.NationalId == nationalId, cancellationToken);

    public async Task<bool> EmailUsedByAnotherUserAsync(
        string email,
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context.Users.AsNoTracking().AnyAsync(x => x.Id != userId && x.Email == email, cancellationToken)
        || await context
            .UserProfile.AsNoTracking()
            .AnyAsync(x => x.FkUserId != userId && x.Email == email, cancellationToken);

    public async Task<bool> PhoneNumberUsedByAnotherUserAsync(
        string phoneNumber,
        string userId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Users.AsNoTracking()
            .AnyAsync(x => x.Id != userId && x.PhoneNumber == phoneNumber, cancellationToken)
        || await context
            .UserProfile.AsNoTracking()
            .AnyAsync(x => x.FkUserId != userId && x.PhoneNumber == phoneNumber, cancellationToken);

    public async Task<bool> NationalityExistsAsync(int nationalityId, CancellationToken cancellationToken = default) =>
        await context
            .Set<LookUp>()
            .AsNoTracking()
            .AnyAsync(x => x.Id == nationalityId && x.FkLookupTypeId == NationalityLookupTypeId, cancellationToken);

    // Qualified because core.Entities.Lookup also has a LookupType (the entity).
    private const int NationalityLookupTypeId = (int)core.Enum.Enum.LookupType.Nationality;

    // Staff are created the same way as applicants (same provider, national id as user name), so
    // the role is the only thing that tells them apart.
    private IQueryable<UserProfileEntity> ExternalUserProfiles() =>
        context
            .UserProfile.AsNoTracking()
            .Where(profile =>
                context.UserRoles.Any(userRole =>
                    userRole.UserId == profile.FkUserId
                    && context.Roles.Any(role =>
                        role.Id == userRole.RoleId && role.Name == ApplicationRoleNames.Applicant
                    )
                )
                && !context.UserRoles.Any(userRole =>
                    userRole.UserId == profile.FkUserId
                    && context.Roles.Any(role =>
                        role.Id == userRole.RoleId && role.Name != ApplicationRoleNames.Applicant
                    )
                )
            );

    private static IQueryable<ExternalAccountDataModel> ToExternalAccountData(IQueryable<UserProfileEntity> query) =>
        query.Select(x => new ExternalAccountDataModel
        {
            Id = x.Id,
            FkUserId = x.FkUserId,
            UserName = x.User.UserName,
            NationalId = x.NationalId,
            FullNameAr = x.FullNameAr,
            FullNameEn = x.FullNameEn,
            PhoneNumber = x.PhoneNumber,
            Email = x.Email,
            NationalityId = x.NationalityId,
            NationalityAr = x.Nationality.LookupAr,
            NationalityEn = x.Nationality.LookupEn,
            IsPhoneVerified = x.IsPhoneVerified,
            IsEmailVerified = x.IsEmailVerified,
            CommercialRecords = x
                .LinkedAccounts.Where(l => l.Company != null)
                .Select(l => l.Company.UnionNumber)
                .ToList(),
            RequestNumbers = x.LinkedAccounts.Select(l => l.RequestNumber).ToList(),
        });

    #endregion
}
