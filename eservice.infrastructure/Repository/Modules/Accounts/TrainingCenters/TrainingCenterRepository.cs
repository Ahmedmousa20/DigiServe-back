using core.Entities.Accounts.TrainingCenters;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.TrainingCenters;

public sealed class TrainingCenterRepository : GenericRepository<TrainingCenter>, ITrainingCenterRepository
{
    public TrainingCenterRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<TrainingCenter> GetByLinkedAccountIdAsync(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    ) =>
        context
            .TrainingCenters.AsNoTracking()
            .Where(x => x.FkLinkedAccountId == linkedAccountId)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(x => x.CreationUser)
            .FirstAsync(cancellationToken);

    public Task<TrainingCenter> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        context
            .TrainingCenters.AsNoTracking()
            .Where(x => x.LinkedAccount.RequestNumber == requestNumber)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.EntityType)
            .Include(x => x.LinkedAccount)
            .ThenInclude(x => x.Status)
            .Include(x => x.CreationUser)
            .FirstAsync(cancellationToken);
}
