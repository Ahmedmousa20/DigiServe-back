using core.Entities.Accounts.Governmentals;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.Governmentals;

public sealed class GovernmentalRepository : GenericRepository<Governmental>, IGovernmentalRepository
{
    public GovernmentalRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<Governmental> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Governmentals.AsNoTracking()
            .Where(x => x.FkLinkedAccountId == linkedAccountId)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .FirstAsync(cancellationToken);
    }

    public Task<Governmental> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return context
            .Governmentals.AsNoTracking()
            .Where(x => x.LinkedAccount.RequestNumber == requestNumber)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .FirstAsync(cancellationToken);
    }
}
