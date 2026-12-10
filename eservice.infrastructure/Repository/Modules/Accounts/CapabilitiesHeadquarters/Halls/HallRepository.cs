using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.Extensions;
using Core.FilterParamsModels;
using core.FilterParamsModels.Accounts.Halls;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.CapabilitiesHeadquarters.Halls;

public sealed class HallRepository : GenericRepository<Hall>, IHallRepository
{
    public HallRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IReadOnlyCollection<Hall>> PaginateAsync(
        PagingAndSortingParams pagingAndSortingParams,
        HallFilterParams hallFilterParams,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<Hall>().AsNoTracking().AsQueryable();
        if (hallFilterParams.HasValue() && hallFilterParams.LocationId.HasValue)
        {
            query = query.Where(x => x.FKCapabilitiesHeadquarterId == hallFilterParams.LocationId.Value);
        }
        // query = query.Paginate(pagingAndSortingParams.PageNumber, pagingAndSortingParams.PageSize);
        return await query.ToListAsync(cancellationToken);
    }
}
