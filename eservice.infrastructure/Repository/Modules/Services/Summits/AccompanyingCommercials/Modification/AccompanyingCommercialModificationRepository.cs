using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.AccompanyingCommercials.Modification;

public sealed class AccompanyingCommercialModificationRepository
    : GenericRepository<AccompanyingCommercialModification>,
        IAccompanyingCommercialModificationRepository
{
    public AccompanyingCommercialModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<AccompanyingCommercialModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .AccompanyingCommercialModification.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.AccompanyingCommercial)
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
}
