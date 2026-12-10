using Infrastructure.Interfaces;
using StatusEntity = Core.Entities.Admin.Lookup.Status;

namespace infra.Repository.Modules.Lookup;

public interface IStatusRepository : IGenericRepository<StatusEntity>
{
    Task<StatusEntity> GetFirstRecordAsync(CancellationToken cancellationToken = default);
}
