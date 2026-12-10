using core.Entities.Services.Summit.Seminars.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.Seminars.Modification;

public sealed class SeminarModificationRepository
    : GenericRepository<SeminarModification>,
        ISeminarModificationRepository
{
    public SeminarModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<SeminarModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .SeminarModification.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Seminar)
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

    public async Task<SeminarModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.SeminarModification.FirstAsync(x => x.RequestNumber == requestNumber);
}
