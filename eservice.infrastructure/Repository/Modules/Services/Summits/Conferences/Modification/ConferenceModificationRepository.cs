using core.Entities.Services.Summit.Conferences.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.Conferences.Modification;

public sealed class ConferenceModificationRepository
    : GenericRepository<ConferenceModification>,
        IConferenceModificationRepository
{
    public ConferenceModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<ConferenceModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .ConferenceModifications.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Conference)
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

    public async Task<ConferenceModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.ConferenceModifications.FirstAsync(x => x.RequestNumber == requestNumber);
}
