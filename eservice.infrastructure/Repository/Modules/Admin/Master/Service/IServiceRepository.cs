using core.Entities.Master;
using Infrastructure.Interfaces;
using ServiceTable = core.Entities.Master.Service;

namespace infra.Repository.Modules.Admin.Master.Service;

public interface IServiceRepository : IGenericRepository<ServiceTable>
{
    public Task<IEnumerable<ServiceTable>> GetServiceWithItsSubservicesAndEntityType(
        int currentEntityTypeId,
        CancellationToken cancellationToken = default
    );

    public Task<IEnumerable<SupportService>> GetSupportServiceByEntityTypeId(
        int FkEntityTypeId,
        CancellationToken cancellationToken = default
    );

    public Task<IEnumerable<ServiceTable>> GetAvailableServicesByEntityTypeId(
        int entityTypeId,
        CancellationToken cancellationToken = default
    );
}
