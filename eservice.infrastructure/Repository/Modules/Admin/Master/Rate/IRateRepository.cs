using core.Entities.Master;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Admin.Master;

public interface IRateRepository : IGenericRepository<Rate>
{
    Task<object> GetRateStatisticsAsync(
        DateTime? creationDate,
        CancellationToken cancellationToken = default
    );
}
