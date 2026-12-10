using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Accounts.ExternalSpeakers;

public sealed class ExternalSpeakerRepository : GenericRepository<ExternalSpeaker>, IExternalSpeakerRepository
{
    public ExternalSpeakerRepository(ApplicationDBContext context)
        : base(context) { }

    public Task<ExternalSpeaker> GetByRequestNumberAsync(
        string requestNumber,
        CancellationToken cancellationToken = default
    ) =>
        context
            .ExternalSpeaker.AsNoTracking()
            .Include(x => x.Nationality)
            .Include(x => x.Country)
            .FirstOrDefaultAsync(x => x.RequestNumber == requestNumber);
}
