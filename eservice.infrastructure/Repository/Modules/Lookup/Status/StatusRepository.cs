using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using StatusEntity = Core.Entities.Admin.Lookup.Status;

namespace infra.Repository.Modules.Lookup.Status;

public class StatusRepository : GenericRepository<StatusEntity>, IStatusRepository
{
    public StatusRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<StatusEntity> GetFirstRecordAsync(
        CancellationToken cancellationToken = default
    )
    {
        return await context.Status.FirstOrDefaultAsync(cancellationToken);
    }
}
