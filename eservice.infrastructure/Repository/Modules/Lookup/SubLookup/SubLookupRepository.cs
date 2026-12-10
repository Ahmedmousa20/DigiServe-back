using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using SubLookupTable = core.Entities.Lookup.SubLookup;

namespace infra.Repository.Modules.Lookup.SubLookup;

public class SubLookupRepository : GenericRepository<SubLookupTable>, ISubLookupRepository
{
    public SubLookupRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IEnumerable<SubLookupTable>> GetSubLookupByLookId(
        int FkLookupId,
        CancellationToken cancellationToken = default
    )
    {
        var data = await context
            .SubLookup.AsNoTracking()
            .Where(l => l.FkLookupId == FkLookupId && l.IsActive)
            .ToListAsync(cancellationToken);

        return data;
    }

    public async Task<IEnumerable<SubLookupTable>> GetActiveSubLookupByLookupTypeId(
        int lookupTypeId,
        CancellationToken cancellationToken = default
    )
    {
        var data = await (
            from sl in context.SubLookup.AsNoTracking()
            join l in context.LookUp.AsNoTracking() on sl.FkLookupId equals l.Id
            where sl.IsActive && l.IsActive && l.FkLookupTypeId == lookupTypeId
            select sl
        ).ToListAsync(cancellationToken);

        return data;
    }
}
