using core.Entities.Services.Summit.Forums.Modification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.Services.Summits.Forums.Modification;

public sealed class ForumModificationRepository : GenericRepository<ForumModification>, IForumModificationRepository
{
    public ForumModificationRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<ForumModification> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return await context
            .ForumModifications.Where(x => x.RequestNumber == requestNumber)
            .Include(x => x.Location)
            .Include(x => x.Forum)
            .ThenInclude(x => x.Halls)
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

    public async Task<ForumModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    ) => await context.ForumModifications.FirstAsync(x => x.RequestNumber == requestNumber);
}
