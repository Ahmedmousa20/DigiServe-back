using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.AccompanyingConsumptives.Modification;

public sealed class AccompanyingConsumptiveModificationRepository
    : GenericRepository<AccompanyingConsumptiveModification>,
        IAccompanyingConsumptiveModificationRepository
{
    public AccompanyingConsumptiveModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<AccompanyingConsumptiveModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .AccompanyingConsumptiveModification.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.AccompanyingConsumptive)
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
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<AccompanyingConsumptiveModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.AccompanyingConsumptiveModification.FirstAsync(x => x.RequestNumber == requestNumber);
}
