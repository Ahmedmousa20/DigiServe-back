using Infrastructure.Interfaces;
using SubLookupTable = core.Entities.Lookup.SubLookup;

namespace infra.Repository.Modules.Lookup.SubLookup;

public interface ISubLookupRepository : IGenericRepository<SubLookupTable>
{
    public Task<IEnumerable<SubLookupTable>> GetSubLookupByLookId(
        int FkLookupId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// All active sub-lookups whose active parent lookup is of the given lookup type
    /// (e.g. pass the REGION type id to get every city across all regions).
    /// </summary>
    public Task<IEnumerable<SubLookupTable>> GetActiveSubLookupByLookupTypeId(
        int lookupTypeId,
        CancellationToken cancellationToken = default
    );
}
