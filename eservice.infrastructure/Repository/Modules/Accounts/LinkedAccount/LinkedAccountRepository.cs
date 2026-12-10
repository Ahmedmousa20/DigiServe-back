using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
using core.Entities.Accounts;
using core.Entities.Lookup;
using core.Extensions;
using core.FilterParamsModels.Accounts.LinkedAccounts;
using core.Models.Orders;
using Core.Entities.Auth;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Orders;

public sealed class LinkedAccountRepository : GenericRepository<LinkedAccount>, ILinkedAccountRepository
{
    public LinkedAccountRepository(ApplicationDBContext context)
        : base(context) { }

    /// <summary>
    /// Matches linked accounts whose entity name (Arabic or English) contains <paramref name="value"/>,
    /// whatever the entity type - each type keeps its name on its own table.
    /// </summary>
    private static Expression<Func<LinkedAccount, bool>> EntityNameContains(string value) =>
        x =>
            x.Company.Name.Contains(value)
            || x.Company.NameAr.Contains(value)
            || x.Governmental.Name.Contains(value)
            || x.Speaker.FullNameAr.Contains(value)
            || x.Speaker.FullNameEn.Contains(value)
            || x.CapabilitiesHeadquarter.NameAr.Contains(value)
            || x.CapabilitiesHeadquarter.NameEn.Contains(value)
            || x.ProfessionalScientificHealthAssociation.AssociationName.Contains(value)
            || x.CharitableOrganization.AssociationName.Contains(value)
            || x.TrainingCenter.AssociationName.Contains(value);

    /// <summary>
    /// Retrieves a <see cref="LinkedAccount"/> entity along with its related <see cref="UserProfile"/>
    /// based on the provided user identifier (<paramref name="fkUserId"/>).
    /// </summary>
    /// <param name="fkUserId">
    /// The foreign key User ID (from <see cref="UserProfile.FkUserId"/>) used to find the linked account.
    /// </param>
    /// <returns>
    /// Returns the <see cref="LinkedAccount"/> entity including its associated <see cref="UserProfile"/>
    /// if found; otherwise, returns <c>null</c>.
    /// </returns>
    public async Task<LinkedAccount> GetLinkedAccountAsync(
        string fkUserId,
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        return await context
            .LinkedAccounts.Include(l => l.UserProfile)
            .Include(l => l.EntityType)
            .Include(l => l.Company)
            .FirstOrDefaultAsync(l => l.UserProfile.FkUserId == fkUserId && l.Id == linkedAccountId);
    }

    public async Task<int> GetLastLinkedAccountNumberAsync(CancellationToken cancellationToken = default) =>
        await context
            .Set<LinkedAccount>()
            .OrderByDescending(x => x.Number)
            .Select(x => x.Number)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<LinkedAccount> LoadUserProfileAsync(
        string userId,
        string unionNumber,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .LinkedAccounts.AsNoTracking()
            .Include(x => x.UserProfile)
            .ThenInclude(x => x.User)
            .Include(x => x.Company)
            .Where(x => x.UserProfile.FkUserId == userId)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<LinkedAcccountUserProfile> GetLinkedAccountUserProfile(
        int userProfileId,
        CancellationToken cancellationToken
    )
    {
        var result = await (
            //    from user in context.UserProfile.AsNoTracking()

            //    join city in context.Set<City>() on user.FkCityId equals city.Id into cityGroup
            //    from city in cityGroup.DefaultIfEmpty()

            //    join region in context.Set<Region>() on user.RegionId equals region.Id into regionGroup
            //    from region in regionGroup.DefaultIfEmpty()
            from user in context.UserProfile.AsNoTracking()

            join region in context.Set<LookUp>() on user.RegionId equals region.Id into regionGroup
            from region in regionGroup.DefaultIfEmpty()

            join city in context.Set<SubLookup>() on user.FkCityId equals city.Id into cityGroup
            from city in cityGroup.DefaultIfEmpty()

            join nationality in context.Set<LookUp>()
                on user.NationalityId equals nationality.Id
                into nationalityGroup
            from nationality in nationalityGroup.DefaultIfEmpty()

            join gender in context.Set<LookUp>() on user.FkGenderId equals gender.Id into genderGroup
            from gender in genderGroup.DefaultIfEmpty()

            join education in context.Set<LookUp>() on user.EducationLevelId equals education.Id into educationGroup
            from education in educationGroup.DefaultIfEmpty()

            where user.Id == userProfileId

            select new LinkedAcccountUserProfile
            {
                ManagerId = user.Id,
                FullNameEn = user.FullNameEn,
                FullNameAr = user.FullNameAr,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                NationalId = user.NationalId,
                NationalityId = user.NationalityId,
                BirthDate = user.BirthDate,
                GenderId = user.FkGenderId,
                EducationLevelId = user.EducationLevelId != null ? user.EducationLevelId.Value : 0,

                //CityNameAr = city.NameAr,
                //CityNameEn = city.Name,

                //RegionNameAr = region.NameAr,
                //RegionNameEn = region.Name,

                CityNameAr = city.SubLookupAr,
                CityNameEn = city.SubLookupEn,

                RegionNameAr = region.LookupAr,

                RegionNameEn = region.LookupEn,

                NationalityNameAr = nationality.LookupAr,
                NationalityNameEn = nationality.LookupEn,

                GenderNameAr = gender.LookupAr,
                GenderNameEn = gender.LookupEn,

                EducationLevelAr = education.LookupAr,
                EducationLevelEn = education.LookupEn,
            }
        ).FirstOrDefaultAsync(cancellationToken);

        return result!;
    }

    public async Task<LinkedAccount> LoadLinkedAccountByUserIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .LinkedAccounts.Include(x => x.EntityType)
            .AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.Governmental)
            .Include(x => x.ProfessionalScientificHealthAssociation)
            .Include(x => x.TrainingCenter)
            .Include(x => x.CharitableOrganization)
            .Include(x => x.UserProfile)
            .ThenInclude(x => x.User)
            .Include(x => x.Status)
            // .Where(x => x.Id == linkedAccountId)
            .FirstOrDefaultAsync(x => x.Id == linkedAccountId, cancellationToken);

    public async Task<LinkedAccount> GetWithEntityByIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<LinkedAccount>()
            .AsNoTracking()
            .Include(x => x.EntityType)
            .Include(x => x.Company)
            .FirstAsync(x => x.Id == linkedAccountId, cancellationToken);

    public async Task<PaginatedResult<LinkedAccountExternalUsers>> GetLinkedAccountExternalUsersAsync(
        LinkedAccountExternalUsersFilterParams filterParams,
        PagingAndSortingParams pagingParams,
        CancellationToken cancellationToken
    )
    {
        var query = context
            .Set<LinkedAccount>()
            .AsNoTracking()
            .Include(x => x.Company)
            .Include(x => x.EntityType)
            .AsQueryable();

        // Filtering
        if (filterParams.ManagerNameEn.HasValue())
            query = query.Where(x => x.Name.Contains(filterParams.ManagerNameEn));

        if (filterParams.ManagerNameAr.HasValue())
            query = query.Where(x => x.NameAr.Contains(filterParams.ManagerNameAr));

        if (filterParams.ManagerEmail.HasValue())
            query = query.Where(x => x.Email.Contains(filterParams.ManagerEmail));

        if (filterParams.ManagerPhone.HasValue())
            query = query.Where(x => x.PhoneNumber.Contains(filterParams.ManagerPhone));

        if (filterParams.EntityTypeNameAr.HasValue())
            query = query.Where(x => x.EntityType.NameAr.Contains(filterParams.EntityTypeNameAr));

        if (filterParams.EntityTypeNameEn.HasValue())
            query = query.Where(x => x.EntityType.Name.Contains(filterParams.EntityTypeNameEn));
        if (filterParams.CompanyNameEn.HasValue())
            query = query.Where(EntityNameContains(filterParams.CompanyNameEn.Trim()));
        if (filterParams.CompanyNameAr.HasValue())
            query = query.Where(EntityNameContains(filterParams.CompanyNameAr.Trim()));

        if (filterParams.IsServiceSuspended.HasValue)
            query = query.Where(x => x.IsServiceSuspended == filterParams.IsServiceSuspended.Value);

        // Sorting
        if (!string.IsNullOrWhiteSpace(pagingParams.OrderBy))
        {
            var isDesc = string.Equals(pagingParams.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
            query = pagingParams.OrderBy switch
            {
                nameof(LinkedAccountExternalUsers.AccountNumber) => isDesc
                    ? query.OrderByDescending(x => x.Number)
                    : query.OrderBy(x => x.Number),
                nameof(LinkedAccountExternalUsers.ManagerNameEn) => isDesc
                    ? query.OrderByDescending(x => x.Name)
                    : query.OrderBy(x => x.Name),
                nameof(LinkedAccountExternalUsers.CreationDate) => isDesc
                    ? query.OrderByDescending(x => x.CreationDate)
                    : query.OrderBy(x => x.CreationDate),
                _ => query.OrderBy(x => x.Id),
            };
        }

        // Count total items before pagination
        var totalItems = await query.CountAsync(cancellationToken);

        // Apply pagination at DB level
        var pagedData = await query
            .Skip((pagingParams.PageNumber - 1) * pagingParams.PageSize)
            .Take(pagingParams.PageSize)
            .Select(la => new LinkedAccountExternalUsers
            {
                Id = la.Id,
                AccountNumber = la.Number,
                ManagerPhone = la.PhoneNumber,
                ManagerNameEn = la.Name,
                ManagerNameAr = la.NameAr,
                ManagerEmail = la.Email,
                ManagerId = (int)la.UserProfileId,
                IsPhoneNumberVerified = la.IsPhoneNumberVerified,
                EntityTypeId = la.EntityTypeId,
                EntityTypeNameEn = la.EntityType.Name,
                EntityTypeNameAr = la.EntityType.NameAr,
                CompanyId = la.Company != null ? la.Company.Id : (int?)null,
                CompanyAnnualConfirmationDate = la.Company != null ? la.Company.AnnualConfirmationDate : null,
                CompanyActivityCommercialType = la.Company != null ? la.Company.ActivityCommercialType : null,
                CompanySourceCommercialName = la.Company != null ? la.Company.SourceCommercialName : null,
                // Entity name / commercial record / id live on a different table per entity type
                // (a linked account has only one of them), so take whichever one exists.
                CompanyNameEn =
                    la.Company.Name
                    ?? la.Governmental.Name
                    ?? la.CapabilitiesHeadquarter.NameEn
                    ?? la.Speaker.FullNameEn
                    ?? la.ProfessionalScientificHealthAssociation.AssociationName
                    ?? la.CharitableOrganization.AssociationName
                    ?? la.TrainingCenter.AssociationName,
                CompanyNameAr =
                    la.Company.NameAr
                    ?? la.Governmental.Name
                    ?? la.CapabilitiesHeadquarter.NameAr
                    ?? la.Speaker.FullNameAr
                    ?? la.ProfessionalScientificHealthAssociation.AssociationName
                    ?? la.CharitableOrganization.AssociationName
                    ?? la.TrainingCenter.AssociationName,
                CompanyCommercialRecord =
                    la.Company.UnionNumber
                    ?? la.CapabilitiesHeadquarter.UnionNumber
                    ?? la.ProfessionalScientificHealthAssociation.UnionNumber
                    ?? la.CharitableOrganization.UnionNumber
                    ?? la.TrainingCenter.UnionNumber,
                CompanySSN =
                    la.Company.SSN
                    ?? la.CapabilitiesHeadquarter.SSN
                    ?? la.Speaker.SSN
                    ?? la.ProfessionalScientificHealthAssociation.IdentityNumber
                    ?? la.CharitableOrganization.IdentityNumber
                    ?? la.TrainingCenter.IdentityNumber,
                IsServiceSuspended = la.IsServiceSuspended,
                CreationDate = la.CreationDate,
            })
            .ToListAsync(cancellationToken);

        var totalPages = totalItems > 0 ? (int)Math.Ceiling((double)totalItems / pagingParams.PageSize) : 0;

        return new PaginatedResult<LinkedAccountExternalUsers>
        {
            List = pagedData,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = pagingParams.PageNumber,
                PageSize = pagingParams.PageSize,
                TotalItems = totalItems,
            },
        };
    }

    /// <summary>
    /// LINQ replacement for the Accounts_LinkedAccount_GetAllLinkedAccount stored procedure
    /// (same filters, sort options and output columns), plus filtering by request number.
    /// </summary>
    public async Task<PaginatedResult<AdminLinkedAccount>> GetAdminLinkedAccountsAsync(
        AdminLinkedAccountFilterParams filterParams,
        PagingAndSortingParams pagingParams,
        CancellationToken cancellationToken
    )
    {
        filterParams ??= new AdminLinkedAccountFilterParams();

        var query = context.Set<LinkedAccount>().AsNoTracking().AsQueryable();

        // Filtering
        if (filterParams.EntityTypeId.HasValue)
            query = query.Where(x => x.EntityTypeId == filterParams.EntityTypeId.Value);

        if (filterParams.Id.HasValue)
            query = query.Where(x => x.Id == filterParams.Id.Value);

        if (filterParams.RequestNumber.HasValue())
        {
            var requestNumber = filterParams.RequestNumber.Trim();
            query = query.Where(x => x.RequestNumber.Contains(requestNumber));
        }

        if (filterParams.EntityName.HasValue())
            query = query.Where(EntityNameContains(filterParams.EntityName.Trim()));

        if (filterParams.ManagerName.HasValue())
        {
            var managerName = filterParams.ManagerName.Trim();
            query = query.Where(x => x.Name.Contains(managerName) || x.NameAr.Contains(managerName));
        }

        if (filterParams.PhoneNumber.HasValue())
        {
            var phoneNumber = filterParams.PhoneNumber.Trim();
            query = query.Where(x => x.PhoneNumber.Contains(phoneNumber));
        }

        if (filterParams.Email.HasValue())
        {
            var email = filterParams.Email.Trim();
            query = query.Where(x => x.Email.Contains(email));
        }

        if (filterParams.CommercialRecord.HasValue())
        {
            var commercialRecord = filterParams.CommercialRecord.Trim();
            query = query.Where(x => x.Company.UnionNumber.Contains(commercialRecord));
        }

        if (filterParams.IdOrPassport.HasValue())
        {
            var idOrPassport = filterParams.IdOrPassport.Trim();
            query = query.Where(x => x.Company.SSN.Contains(idOrPassport));
        }

        if (filterParams.StatusId.HasValue)
            query = query.Where(x => x.StatusId == filterParams.StatusId.Value);

        if (filterParams.IsActive.HasValue)
            query = query.Where(x => x.Status.IsActive == filterParams.IsActive.Value);

        if (filterParams.CreationDate.HasValue)
        {
            var creationDate = filterParams.CreationDate.Value.Date;
            query = query.Where(x => x.CreationDate.Date == creationDate);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        // Sorting (defaults to CreationDate DESC, like the stored procedure)
        var isDesc =
            string.IsNullOrWhiteSpace(pagingParams.SortDir)
            || string.Equals(pagingParams.SortDir, "desc", StringComparison.OrdinalIgnoreCase);
        var orderBy = string.IsNullOrWhiteSpace(pagingParams.OrderBy)
            ? nameof(AdminLinkedAccount.CreationDate)
            : pagingParams.OrderBy;
        query = orderBy switch
        {
            nameof(AdminLinkedAccount.ManagerNameEn) => isDesc
                ? query.OrderByDescending(x => x.Name)
                : query.OrderBy(x => x.Name),
            nameof(AdminLinkedAccount.ManagerEmail) => isDesc
                ? query.OrderByDescending(x => x.Email)
                : query.OrderBy(x => x.Email),
            nameof(AdminLinkedAccount.EntityTypeNameEn) => isDesc
                ? query.OrderByDescending(x => x.EntityType.Name)
                : query.OrderBy(x => x.EntityType.Name),
            nameof(AdminLinkedAccount.StatusNameEn) => isDesc
                ? query.OrderByDescending(x => x.Status.Name)
                : query.OrderBy(x => x.Status.Name),
            nameof(AdminLinkedAccount.RequestNumber) => isDesc
                ? query.OrderByDescending(x => x.RequestNumber)
                : query.OrderBy(x => x.RequestNumber),
            _ => isDesc ? query.OrderByDescending(x => x.CreationDate) : query.OrderBy(x => x.CreationDate),
        };

        // Apply pagination at DB level
        var pagedData = await query
            .Skip((pagingParams.PageNumber - 1) * pagingParams.PageSize)
            .Take(pagingParams.PageSize)
            .Select(la => new AdminLinkedAccount
            {
                Id = la.Id,
                AccountNumber = la.Number,
                RequestNumber = la.RequestNumber,
                RequestId = la.RequestId,
                ManagerPhone = la.PhoneNumber,
                ManagerNameEn = la.Name,
                ManagerNameAr = la.NameAr,
                ManagerEmail = la.Email,
                ManagerId = la.UserProfileId,
                IsPhoneNumberVerified = la.IsPhoneNumberVerified,
                EntityTypeId = la.EntityTypeId,
                EntityTypeNameEn = la.EntityType.Name,
                EntityTypeNameAr = la.EntityType.NameAr,
                IsActive = la.Status.IsActive,
                StatusId = la.StatusId,
                StatusNameEn = la.Status.Name,
                StatusNameAr = la.Status.NameAr,
                CompanyId = la.Company != null ? la.Company.Id : (int?)null,
                CompanyAnnualConfirmationDate = la.Company != null ? la.Company.AnnualConfirmationDate : null,
                CompanyCommercialRecord = la.Company != null ? la.Company.UnionNumber : null,
                CompanyActivityCommercialType = la.Company != null ? la.Company.ActivityCommercialType : null,
                CompanySourceCommercialName = la.Company != null ? la.Company.SourceCommercialName : null,
                CompanyNameEn = la.Company != null ? la.Company.Name : null,
                CompanyNameAr = la.Company != null ? la.Company.NameAr : null,
                CompanySSN = la.Company != null ? la.Company.SSN : null,
                GovernmentOrganizationName = la.Governmental != null ? la.Governmental.Name : null,
                SpeakerNameAr = la.Speaker != null ? la.Speaker.FullNameAr : null,
                SpeakerNameEn = la.Speaker != null ? la.Speaker.FullNameEn : null,
                HostingVenueNameAr = la.CapabilitiesHeadquarter != null ? la.CapabilitiesHeadquarter.NameAr : null,
                HostingVenueNameEn = la.CapabilitiesHeadquarter != null ? la.CapabilitiesHeadquarter.NameEn : null,
                ProfessionalScientificHealthAssociationName =
                    la.ProfessionalScientificHealthAssociation != null
                        ? la.ProfessionalScientificHealthAssociation.AssociationName
                        : null,
                CharitableOrganizationName =
                    la.CharitableOrganization != null ? la.CharitableOrganization.AssociationName : null,
                TrainingCenterName = la.TrainingCenter != null ? la.TrainingCenter.AssociationName : null,
                CreationDate = la.CreationDate,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<AdminLinkedAccount>
        {
            List = pagedData,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = pagingParams.PageNumber,
                PageSize = pagingParams.PageSize,
                TotalItems = totalItems,
            },
        };
    }

    public async Task<int> GetCountLinkedAccount(int fkUserId, CancellationToken cancellationToken)
    {
        return await context.LinkedAccounts.Where(x => x.StatusId == fkUserId).CountAsync(cancellationToken);
    }

    public async Task<string> GetLastLinkedAccountRequestNumberAsync(
        int entityTypeId,
        EntityTypesEnum entityTypeEnum,
        CancellationToken cancellationToken = default
    ) =>
        await context
            .Set<LinkedAccount>()
            //.Where(x => x.EntityTypeId == entityTypeId && x.EntityTypeId == (int)entityTypeEnum)
            .OrderByDescending(x => x.Id)
            .Select(x => x.RequestNumber)
            .FirstOrDefaultAsync(cancellationToken);

    // Sequences below this belong to legacy request numbers.
    private const long FirstRequestNumberSequence = 70_000;

    // Runs inside the caller's transaction. The app lock (owner = Transaction) is held until that transaction commits or
    // rolls back, so registrations are serialized until each new row is committed, and MAX() therefore sees every
    // number in use. READCOMMITTEDLOCK makes the read return the latest committed rows even when the caller runs under
    // SNAPSHOT isolation (RegisterLinkedAccountHandler) or read-committed snapshot, which would otherwise return a stale
    // view and hand out a duplicate.
    private const string NextRequestNumberSql = """
        DECLARE @resource nvarchar(100) = N'LinkedAccountRequestNumber:' + @prefix + CAST(@year AS nvarchar(4));
        DECLARE @lock int;
        EXEC @lock = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;

        IF @lock < 0
            THROW 51000, N'Could not acquire the linked account request number lock.', 1;

        DECLARE @last bigint = (
            SELECT MAX(TRY_CAST(SUBSTRING([RequestNumber], LEN(@prefix) + 6, 20) AS bigint))
            FROM [Accounts].[LinkedAccount] WITH (READCOMMITTEDLOCK)
            WHERE [RequestNumber] LIKE @prefix + CAST(@year AS nvarchar(4)) + N'-%'
        );

        SELECT CASE WHEN ISNULL(@last, 0) < @first THEN @first ELSE @last + 1 END;
        """;

    public async Task<string> NextLinkedAccountRequestNumberAsync(
        EntityTypesEnum entityType,
        CancellationToken cancellationToken = default
    )
    {
        var transaction =
            context.Database.CurrentTransaction?.GetDbTransaction()
            ?? throw new InvalidOperationException(
                $"{nameof(NextLinkedAccountRequestNumberAsync)} must be called inside an open transaction."
            );

        string prefix = entityType.GetPrefix();
        int year = DateTime.UtcNow.Year;

        await using var command = context.Database.GetDbConnection().CreateCommand();
        command.Transaction = transaction;
        command.CommandText = NextRequestNumberSql;
        AddParameter(command, "@prefix", DbType.String, prefix);
        AddParameter(command, "@year", DbType.Int32, year);
        AddParameter(command, "@first", DbType.Int64, FirstRequestNumberSequence);

        var sequence = Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
        return $"{prefix}{year}-{sequence}";
    }

    private static void AddParameter(DbCommand command, string name, DbType type, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.DbType = type;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    public async Task<LinkedAccount?> GetProfileLinkedAccountAsync(
        int linkedAccountId,
        CancellationToken cancellationToken
    )
    {
        return await context
            .LinkedAccounts.AsNoTracking()
            .Include(x => x.Status)
            .Include(x => x.EntityType)
            .Include(x => x.Company)
            .ThenInclude(x => x.City)
            .FirstOrDefaultAsync(x => x.Id == linkedAccountId, cancellationToken);
    }

    public Task<int> GetEntityTypeForLinkedAccountAsync(
        int linkedAccount,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .LinkedAccounts.Where(x => x.Id == linkedAccount)
            .Select(x => x.EntityTypeId)
            .FirstAsync(cancellationToken);
    }

    public async Task<bool> IsLinkedAccountActiveAsync(int id, CancellationToken cancellationToken = default) =>
        await context.LinkedAccounts.AnyAsync(
            x => x.Id == id && x.StatusId == (int)LinkedAccountStatus.LinkedAccount,
            cancellationToken
        );

    public async Task<List<LinkedAccount>> LoadLinkedAccountExcludeSepcificLinkedAccountAsync(
        int linkedAccountId,
        int userProfileId,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .LinkedAccounts.Where(x => x.Id != linkedAccountId && x.UserProfileId == userProfileId)
            .Include(x => x.EntityType)
            .Include(x => x.Status)
            .ToListAsync(cancellationToken);
    }
}
