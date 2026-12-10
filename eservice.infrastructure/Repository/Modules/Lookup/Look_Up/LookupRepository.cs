using core.Entities.Lookup;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Lookup.Look_Up
{
    public class LookupRepository : GenericRepository<LookUp>, ILookupRepository
    {
        public LookupRepository(ApplicationDBContext context)
            : base(context) { }

        public async Task<IEnumerable<LookUp>> GetLookupByLookUpTypeId(
            int FkLookupTypeId,
            CancellationToken cancellationToken = default
        )
        {
            var data = await context
                .LookUp.AsNoTracking()
                .Where(l => l.FkLookupTypeId == FkLookupTypeId)
                .ToListAsync(cancellationToken);
            return data;
        }
        public async Task<IEnumerable<LookUp>> GetActiveLookupByLookUpTypeId(
            int FkLookupTypeId,
            CancellationToken cancellationToken = default
        )
        {
            var data = await context
                .LookUp.AsNoTracking()
                .Where(l => l.FkLookupTypeId == FkLookupTypeId && l.IsActive)
                .ToListAsync(cancellationToken);
            return data;
        }
    }
}
