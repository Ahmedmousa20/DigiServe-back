using core.Entities.Accounts.Speakers;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.Speakers;

public interface ISpeakerRepository : IGenericRepository<Speaker>
{
    Task<Speaker> GetByLinkedAccountIdAsync(int linkedAccountId, CancellationToken cancellationToken = default);

    Task<Speaker> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
}
