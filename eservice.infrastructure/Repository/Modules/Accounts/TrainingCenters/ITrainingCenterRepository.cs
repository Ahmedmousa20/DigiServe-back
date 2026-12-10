using core.Entities.Accounts.TrainingCenters;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Accounts.TrainingCenters;

public interface ITrainingCenterRepository : IGenericRepository<TrainingCenter>
{
    Task<TrainingCenter> GetByLinkedAccountIdAsync(int linkedAccountId, CancellationToken cancellationToken = default);

    Task<TrainingCenter> GetByRequestNumberAsync(string requestNumber, CancellationToken cancellationToken = default);
}
