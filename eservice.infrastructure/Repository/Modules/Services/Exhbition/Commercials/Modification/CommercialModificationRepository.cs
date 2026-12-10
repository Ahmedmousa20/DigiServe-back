using core.Entities.Services.Exhibition.Commercials.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Exhbition.Commercials.Modification;

public sealed class CommercialModificationRepository
    : GenericRepository<CommercialModification>,
        ICommercialModificationRepository
{
    public CommercialModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<CommercialModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .CommercialModification.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Commercial)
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

    public async Task<CommercialModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.CommercialModification.FirstAsync(x => x.RequestNumber == requestNumber);
}
