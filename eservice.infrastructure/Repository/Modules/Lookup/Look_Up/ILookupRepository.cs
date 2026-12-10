using core.Entities.Lookup;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Lookup.Look_Up;

public interface ILookupRepository : IGenericRepository<LookUp>
{
    public Task<IEnumerable<LookUp>> GetLookupByLookUpTypeId(
        int Fk_LookupType,
        CancellationToken cancellationToken = default
    );

    public Task<IEnumerable<LookUp>> GetActiveLookupByLookUpTypeId(
    int FkLookupTypeId,
    CancellationToken cancellationToken = default
    );
}
