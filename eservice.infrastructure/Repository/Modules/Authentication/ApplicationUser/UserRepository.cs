using core.Extensions;
using Core.FilterParamsModels;
using core.FilterParamsModels.Auth;
using core.Models.Auth;
using Core.Models.Auth;
using core.Models.Login;
using core.Models.SharedModels;
using Core.SharedModels.Response;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Authentication.User;

public sealed class UserRepository : GenericRepository<ApplicationUser>, IUserRepository
{
    private readonly IUserContext userContext;

    public UserRepository(ApplicationDBContext context, IUserContext userContext)
        : base(context)
    {
        this.userContext = userContext;
    }

    public async Task<ApplicationUser> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<ApplicationUser>()
            .Include(x => x.Profile)
            .ThenInclude(x => x.LinkedAccounts)
            .Include(x => x.Auditing)
            .FirstOrDefaultAsync(x => x.UserName == username);

    public async Task<ApplicationUser> GetByIdForLogoutAsync(
        string id,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<ApplicationUser>()
            .Where(x => x.Id == id)
            .Include(x => x.Security)
            .FirstAsync(cancellationToken);

    public async Task<ApplicationUser> GetByEmailForSendOtpAsync(
        string email,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<ApplicationUser>()
            .Where(x => x.Email.ToLower() == email.ToLower())
            .Include(x => x.Security)
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ApplicationUser> GetByPhoneForSendOtpAsync(
        string phone,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<ApplicationUser>()
            .Where(x => x.PhoneNumber == phone)
            .Include(x => x.Security)
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<ApplicationUser> GetByPhoneAsync(string phone, CancellationToken cancellationToken = default) =>
        await context.Set<ApplicationUser>().FirstOrDefaultAsync(x => x.PhoneNumber == phone);

    public async Task<ApplicationUser> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await context.Set<ApplicationUser>().FirstOrDefaultAsync(x => x.Email == email);

    public async Task<ApplicationUser> GetProfileByIdAsync(string id, CancellationToken cancellationToken = default) =>
        await context
            .Set<ApplicationUser>()
            .Include(x => x.Profile)
            .ThenInclude(x => x.Nationality)
            .Include(x => x.Profile)
            .Include(x => x.Profile)
            .ThenInclude(x => x.Gender)
            .Include(x => x.Profile)
            .ThenInclude(x => x.City)
            .Include(x => x.Profile)
            .ThenInclude(x => x.Region)
            .Include(x => x.Profile)
            .ThenInclude(x => x.LinkedAccounts)
            .ThenInclude(x => x.Company)
            .Where(x => x.Id == id)
            .FirstAsync(cancellationToken);

    public async Task<ApplicationUser> GetProfileForUpdateAsync(
        string id,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<ApplicationUser>()
            .Include(x => x.Profile)
            .Where(x => x.Id == id)
            .FirstAsync(cancellationToken);

    public async Task<IEnumerable<ApplicationUser>> GetUsersByRoleId(
        string RoleId,
        CancellationToken cancellationToken = default
    )
    {
        var data = await (
            from ur in context.UserRoles
            join u in context.Users on ur.UserId equals u.Id
            where ur.RoleId == RoleId
            select u
        ).ToListAsync(cancellationToken);
        return data;
    }

    public Task<ApplicationUser> GetByUsernameWithLinkedAccountsAsync(
        string username,
        CancellationToken cancellationToken = default
    ) =>
        context
            .Set<ApplicationUser>()
            .Where(x => x.UserName == username)
            .Include(x => x.Profile)
            .ThenInclude(x => x.LinkedAccounts)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<(int TotalCount, List<ListEmployeesResultModel> Employees)> ListEmployeesAsync(
        ListEmpoyeesFilter listEmpoyeesFilter,
        CancellationToken cancellationToken = default
    )
    {
        // Determine the highest license role rank the current user holds, then allow
        // listing employees whose role rank is at or below it:
        //   EmpLic     -> EmpLic only
        //   ManLic     -> EmpLic + ManLic
        //   GenManLic  -> EmpLic + ManLic + GenManLic
        var currentRoleNames = userContext.RoleNames.Exist ? userContext.RoleNames.Value : Enumerable.Empty<string>();

        var currentMaxRank =
            RoleNames.RoleRank.Where(x => currentRoleNames.Contains(x.Key)).Select(x => (int?)x.Value).Max() ?? 0;

        var allowedRoleIds = new List<string>();
        if (currentMaxRank >= RoleNames.RoleRank[RoleNames.EmpLicName])
            allowedRoleIds.Add(RoleNames.EmpLic);
        if (currentMaxRank >= RoleNames.RoleRank[RoleNames.ManLicName])
            allowedRoleIds.Add(RoleNames.ManLic);
        if (currentMaxRank >= RoleNames.RoleRank[RoleNames.GenManLicName])
            allowedRoleIds.Add(RoleNames.GenManLic);

        var query =
            from p in context.UserProfile.AsNoTracking()
            join u in context.Users on p.FkUserId equals u.Id
            join ur in context.UserRoles on u.Id equals ur.UserId
            join r in context.Roles on ur.RoleId equals r.Id
            where allowedRoleIds.Contains(r.Id)
            select p;

        query = query.Where(x =>
            x.FkUserId != userContext.UserId.Value
            && (!listEmpoyeesFilter.ExcludedUserId.HasValue() || x.FkUserId != listEmpoyeesFilter.ExcludedUserId)
        );

        var totalCount = await query.CountAsync(cancellationToken);

        var employees = await query
            .Select(u => new ListEmployeesResultModel(u.FullNameAr, u.FullNameEn, u.FkUserId))
            .ToListAsync(cancellationToken);

        return (totalCount, employees);
    }

    public async Task<(ApplicationUser User, List<ApplicationRole> Roles)> GetUserWithRolesByIdAsync(
        string userId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await context
            .Users.Where(u => u.Id == userId)
            .Include(u => u.Profile)
            .Include(u => u.Auditing)
            .Select(u => new
            {
                User = u,
                Roles = context
                    .UserRoles.Where(ur => ur.UserId == u.Id)
                    .Join(context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r)
                    .ToList(),
            })
            .FirstOrDefaultAsync(cancellationToken);
        return (result.User, result.Roles);
    }

    public async Task<PaginatedResult<InternalUserProfileModel>> ListInternalUsersAsync(
        PagingAndSortingParams paging,
        InternalUserProfileFilterParams filter,
        CancellationToken cancellationToken = default
    )
    {
        // List (not array): with C# 14 first-class spans, array.Contains binds to
        // MemoryExtensions.Contains(ReadOnlySpan<T>), which EF Core can't evaluate in a query.
        var internalRoleNames = new List<string>
        {
            RoleNames.ExtendInvoicesUserName,
            RoleNames.UpdateAccountsDataUserName,
            RoleNames.ReadOnlyUserName,
            RoleNames.GenManLicName,
            RoleNames.ManLicName,
            RoleNames.EmpLicName,
        };

        var query =
            from profile in context.UserProfile.AsNoTracking()
            join user in context.Users.AsNoTracking() on profile.FkUserId equals user.Id
            where
                context.UserRoles.Any(ur =>
                    ur.UserId == user.Id
                    && context.Roles.Any(role => role.Id == ur.RoleId && internalRoleNames.Contains(role.RoleName!))
                )
            select new { profile, user };

        if (!string.IsNullOrWhiteSpace(filter.FullNameEn))
            query = query.Where(x => x.profile.FullNameEn != null && x.profile.FullNameEn.Contains(filter.FullNameEn));
        if (!string.IsNullOrWhiteSpace(filter.FullNameAr))
            query = query.Where(x => x.profile.FullNameAr.Contains(filter.FullNameAr));
        if (!string.IsNullOrWhiteSpace(filter.NationalId))
            query = query.Where(x => x.profile.NationalId.Contains(filter.NationalId));
        if (!string.IsNullOrWhiteSpace(filter.Email))
            query = query.Where(x => x.user.Email != null && x.user.Email.Contains(filter.Email));
        if (!string.IsNullOrWhiteSpace(filter.PhoneNumber))
            query = query.Where(x => x.user.PhoneNumber != null && x.user.PhoneNumber.Contains(filter.PhoneNumber));
        if (!string.IsNullOrWhiteSpace(filter.UserName))
            query = query.Where(x => x.user.UserName != null && x.user.UserName.Contains(filter.UserName));
        if (filter.FkJobId.HasValue)
            query = query.Where(x => x.profile.FkJobId == filter.FkJobId);
        if (filter.FkDepartmentId.HasValue)
            query = query.Where(x => x.profile.FkDepartmentId == filter.FkDepartmentId);
        if (filter.IsActive.HasValue)
            query = query.Where(x => x.user.IsActive == filter.IsActive);

        query = (paging.OrderBy?.ToLowerInvariant(), paging.SortDir?.ToLowerInvariant()) switch
        {
            ("creationdate", "desc") => query.OrderByDescending(x => x.profile.CreationDate),
            ("creationdate", _) => query.OrderBy(x => x.profile.CreationDate),
            ("fullnamear", "desc") => query.OrderByDescending(x => x.profile.FullNameAr),
            ("fullnamear", _) => query.OrderBy(x => x.profile.FullNameAr),
            ("fullnameen", "desc") => query.OrderByDescending(x => x.profile.FullNameEn),
            ("fullnameen", _) => query.OrderBy(x => x.profile.FullNameEn),
            ("nationalid", "desc") => query.OrderByDescending(x => x.profile.NationalId),
            ("nationalid", _) => query.OrderBy(x => x.profile.NationalId),
            ("email", "desc") => query.OrderByDescending(x => x.user.Email),
            ("email", _) => query.OrderBy(x => x.user.Email),
            ("username", "desc") => query.OrderByDescending(x => x.user.UserName),
            ("username", _) => query.OrderBy(x => x.user.UserName),
            _ => query.OrderBy(x => x.profile.FullNameEn),
        };

        var totalItems = await query.CountAsync(cancellationToken);
        var page = await query
            .Skip((paging.PageNumber - 1) * paging.PageSize)
            .Take(paging.PageSize)
            .Select(x => new InternalUserProfileModel
            {
                Id = x.profile.Id,
                FullNameEn = x.profile.FullNameEn!,
                FullNameAr = x.profile.FullNameAr,
                NationalId = x.profile.NationalId,
                Email = x.user.Email,
                PhoneNumber = x.profile.PhoneNumber,
                UserName = x.user.UserName,
                FkJobId = x.profile.FkJobId,
                FkDepartmentId = x.profile.FkDepartmentId,
                JobNameAr = x.profile.Job != null ? x.profile.Job.LookupAr : null,
                JobNameEn = x.profile.Job != null ? x.profile.Job.LookupEn : null,
                DepartmentNameAr = x.profile.Department != null ? x.profile.Department.LookupAr : null,
                DepartmentNameEn = x.profile.Department != null ? x.profile.Department.LookupEn : null,
                IsActive = x.user.IsActive,
                FkUserId = x.user.Id,
            })
            .ToListAsync(cancellationToken);

        var userIds = page.Select(x => x.FkUserId).ToList();
        var roles = await (
            from userRole in context.UserRoles.AsNoTracking()
            join role in context.Roles.AsNoTracking() on userRole.RoleId equals role.Id
            where userIds.Contains(userRole.UserId) && internalRoleNames.Contains(role.RoleName!)
            select new { userRole.UserId, userRole.RoleId }
        ).ToListAsync(cancellationToken);

        foreach (var item in page)
            item.RolesToUser = roles.Where(x => x.UserId == item.FkUserId).Select(x => x.RoleId).ToList();

        return new PaginatedResult<InternalUserProfileModel>
        {
            List = page,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = paging.PageNumber,
                PageSize = paging.PageSize,
                TotalItems = totalItems,
            },
        };
    }
}
