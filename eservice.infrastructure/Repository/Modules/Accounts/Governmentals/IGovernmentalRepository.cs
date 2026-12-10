using core.Entities.Accounts.Governmentals;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.Governmentals;

public interface IGovernmentalRepository : IGenericRepository<Governmental>
{
    Task<Governmental> GetByLinkedAccountIdAsync(int linkedAccountId, CancellationToken cancellationToken = default);

    Task<Governmental> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
}
