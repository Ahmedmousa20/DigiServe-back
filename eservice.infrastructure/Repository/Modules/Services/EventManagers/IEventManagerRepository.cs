using core.Entities.Services;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.EventManagers;

public interface IEventManagerRepository : IGenericRepository<EventManager>
{
    Task<EventManager> GetByIdForPreviewAsync(int id, CancellationToken cancellationToken = default);
}
