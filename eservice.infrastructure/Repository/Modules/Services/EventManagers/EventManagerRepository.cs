using core.Entities.Services;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.EventManagers;

public sealed class EventManagerRepository : GenericRepository<EventManager>, IEventManagerRepository
{
    public EventManagerRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<EventManager> GetByIdForPreviewAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context
            .Set<EventManager>()
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Include(x => x.DocumentType)
            .Include(x => x.Nationality)
            .Include(x => x.EducationLevel)
            .Include(x => x.Gander)
            .Include(x => x.UserProfile)
            .FirstAsync(cancellationToken);
    }
}
