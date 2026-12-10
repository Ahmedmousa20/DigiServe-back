using core.Entities.Master;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using ServiceTable = core.Entities.Master.Service;

namespace infra.Repository.Modules.Admin.Master.Service;

public class ServiceRepository : GenericRepository<ServiceTable>, IServiceRepository
{
    private readonly ApplicationDBContext _context;

    public ServiceRepository(ApplicationDBContext context)
        : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ServiceTable>> GetServiceWithItsSubservicesAndEntityType(
        int currentEntityTypeId,
        CancellationToken cancellationToken = default
    )
    {
        var services = await _context
            .Service.AsNoTracking()
            .Where(s => s.ParentServiceId == null)
            .Where(s =>
                s.SubServices.Any(sub => sub.ServiceEntityTypes.Any(et => et.FkEntityTypeId == currentEntityTypeId))
            )
            .Include(s => s.SubServices)
            .ThenInclude(sub => sub.ServiceEntityTypes)
            .ToListAsync(cancellationToken);

        return services;
    }

    public async Task<IEnumerable<SupportService>> GetSupportServiceByEntityTypeId(
        int FkEntityTypeId,
        CancellationToken cancellationToken = default
    )
    {
        var data = await (_context.SupportService.Where(s => s.FkEntityTypeId == FkEntityTypeId)).ToListAsync(
            cancellationToken
        );
        return data;
        //return default;
    }

    public async Task<IEnumerable<ServiceTable>> GetAvailableServicesByEntityTypeId(
        int entityTypeId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context.Service
            .AsNoTracking()
            .Where(s => s.ServiceEntityTypes.Any(et => et.FkEntityTypeId == entityTypeId))
            .ToListAsync(cancellationToken);
    }
}
