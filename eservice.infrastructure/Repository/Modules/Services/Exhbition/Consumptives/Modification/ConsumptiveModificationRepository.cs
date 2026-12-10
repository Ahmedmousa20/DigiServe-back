using core.Entities.Services.Exhibition.Consumptives.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Exhbition.Consumptives.Modification;

public sealed class ConsumptiveModificationRepository
    : GenericRepository<ConsumptiveModification>,
        IConsumptiveModificationRepository
{
    public ConsumptiveModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<ConsumptiveModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .ConsumptiveModification.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Consumptive)
            .ThenInclude(x => x.ConsumptiveDates)
            .Include(x => x.Consumptive)
            .ThenInclude(x => x.Halls)
            .Include(x => x.Location)
            .Include(x => x.LocationCategory)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.City)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Gender)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.EducationLevel)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Region)
            .Include(x => x.CreationUser)
            .ThenInclude(u => u.Nationality)
            .Include(x => x.Service)
            .Include(x => x.Halls)
            .ThenInclude(x => x.Hall)
            .Include(x => x.CityObject)
            .Include(x => x.RegionObject)
            .Include(x => x.LocationCategory)
            .Include(x => x.ConsumptiveDates)
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ConsumptiveModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) =>
        await context
            .ConsumptiveModification.Include(x => x.Consumptive)
            .ThenInclude(x => x.ConsumptiveDates)
            .Include(x => x.ConsumptiveDates)
            .FirstAsync(x => x.RequestNumber == requestNumber);
}
