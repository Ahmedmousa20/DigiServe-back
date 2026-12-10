using core.Entities.Setting;
using Core.FilterParamsModels;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Core.SharedModels.Response;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Setting.SystemSettings;

public class SystemSettingRepository : GenericRepository<SystemSetting>, ISystemSettingRepository
{
    public SystemSettingRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<PaginatedResult<SystemSettingModel>> GetPagedAsync(
        SystemSettingFilterParams? filter,
        PagingAndSortingParams pagingAndSortingParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = GetAll().AsNoTracking().Include(x => x.Service).AsQueryable();

        query = ApplyFilters(query, filter);
        query = ApplySorting(query, pagingAndSortingParams.OrderBy, pagingAndSortingParams.SortDir);

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pagingAndSortingParams.PageNumber - 1) * pagingAndSortingParams.PageSize)
            .Take(pagingAndSortingParams.PageSize)
            .Select(x => new SystemSettingModel
            {
                Id = x.Id,
                TypeId = x.TypeId ?? 0,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                Value = x.Value,
                Key = x.Key,
                ServiceNameAr = x.Service != null ? x.Service.NameAr : null,
                ServiceNameEn = x.Service != null ? x.Service.Name : null,
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResult<SystemSettingModel>
        {
            List = items,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = pagingAndSortingParams.PageNumber,
                PageSize = pagingAndSortingParams.PageSize,
                TotalItems = totalItems,
            },
        };
    }

    private static IQueryable<SystemSetting> ApplyFilters(
        IQueryable<SystemSetting> query,
        SystemSettingFilterParams? filter
    )
    {
        if (filter == null)
            return query;

        if (filter.TypeId.HasValue)
            query = query.Where(x => x.TypeId == filter.TypeId);

        if (!string.IsNullOrWhiteSpace(filter.NameAr))
            query = query.Where(x => EF.Functions.Like(x.NameAr, $"%{filter.NameAr}%"));

        if (!string.IsNullOrWhiteSpace(filter.NameEn))
            query = query.Where(x => EF.Functions.Like(x.NameEn, $"%{filter.NameEn}%"));

        if (filter.Value.HasValue)
            query = query.Where(x => x.Value == filter.Value);

        return query;
    }

    private static IQueryable<SystemSetting> ApplySorting(
        IQueryable<SystemSetting> query,
        string? orderBy,
        string? sortDir
    )
    {
        if (string.IsNullOrWhiteSpace(orderBy))
            return query.OrderByDescending(x => x.Id);

        var isDescending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        return orderBy switch
        {
            nameof(SystemSetting.CreationDate) => isDescending
                ? query.OrderByDescending(x => x.CreationDate)
                : query.OrderBy(x => x.CreationDate),

            nameof(SystemSetting.TypeId) => isDescending
                ? query.OrderByDescending(x => x.TypeId)
                : query.OrderBy(x => x.TypeId),

            nameof(SystemSetting.NameAr) => isDescending
                ? query.OrderByDescending(x => x.NameAr)
                : query.OrderBy(x => x.NameAr),

            nameof(SystemSetting.NameEn) => isDescending
                ? query.OrderByDescending(x => x.NameEn)
                : query.OrderBy(x => x.NameEn),

            nameof(SystemSetting.Value) => isDescending
                ? query.OrderByDescending(x => x.Value)
                : query.OrderBy(x => x.Value),

            nameof(SystemSetting.Key) => isDescending ? query.OrderByDescending(x => x.Key) : query.OrderBy(x => x.Key),

            "ServiceNameAr" => isDescending
                ? query.OrderByDescending(x => x.Service!.NameAr)
                : query.OrderBy(x => x.Service!.NameAr),

            "ServiceNameEn" => isDescending
                ? query.OrderByDescending(x => x.Service!.Name)
                : query.OrderBy(x => x.Service!.Name),
        };
    }
}
