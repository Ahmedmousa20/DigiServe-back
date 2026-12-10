using Core.Entities.Admin.Setting;
using Core.FilterParamsModels;
using core.FilterParamsModels.Setting;
using core.Models.Setting;
using Core.SharedModels.Response;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using NonObjectionTable = core.Entities.Setting.NonObjection;

namespace infra.Repository.Modules.Setting.NonObjection;

public class NonObjectionRepository : GenericRepository<NonObjectionTable>, INonObjectionRepository
{
    public NonObjectionRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<PaginatedResult<NonObjectionModel>> GetAllNonObjectionByLinqAsync(
        PagingAndSortingParams PagingAndSortingParams,
        NonObjectionFilterParam? Filter = null,
        CancellationToken cancellationToken = default
    )
    {
        // Base query with left join
        var query =
            from no in context.Set<core.Entities.Setting.NonObjection>().AsNoTracking()
            join ev in context.Set<EnumValue>() on no.FkCategoryEntityId equals ev.Id into evGroup
            from ev in evGroup.DefaultIfEmpty()
            where
                (string.IsNullOrEmpty(Filter.NameAr) || no.NameAr.Contains(Filter.NameAr))
                && (string.IsNullOrEmpty(Filter.NameEn) || no.NameEn.Contains(Filter.NameEn))
                && (string.IsNullOrEmpty(Filter.Email) || no.Email.Contains(Filter.Email))
                && (!Filter.IsActive.HasValue || no.IsActive == Filter.IsActive)
                && (!Filter.FkCategoryEntityId.HasValue || no.FkCategoryEntityId == Filter.FkCategoryEntityId)
            select new NonObjectionModel
            {
                Id = no.Id,
                NameAr = no.NameAr,
                NameEn = no.NameEn,
                Email = no.Email,
                IsActive = no.IsActive,
                FkCategoryEntityId = no.FkCategoryEntityId,
                EnumValueEn = ev.Name,
                EnumValueAr = ev.NameAr,
                CreationDate = no.CreationDate,
            };

        // Sorting
        query = query.OrderByDescending(e => e.CreationDate);

        // Pagination
        var totalItems = await query.CountAsync(cancellationToken);

        var data = await query
            .Skip((PagingAndSortingParams.PageNumber - 1) * PagingAndSortingParams.PageSize)
            .Take(PagingAndSortingParams.PageSize)
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(totalItems / (double)PagingAndSortingParams.PageSize);

        return new PaginatedResult<NonObjectionModel>
        {
            List = data,
            PaginationInfo = new PagingInfo
            {
                CurrentPage = PagingAndSortingParams.PageNumber,
                PageSize = PagingAndSortingParams.PageSize,
                TotalItems = totalItems,
            },
        };
    }
}
