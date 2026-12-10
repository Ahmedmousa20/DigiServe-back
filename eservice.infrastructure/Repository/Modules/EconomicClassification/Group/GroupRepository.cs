using core.Entities.EconomicClassification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.EconomicClassification.Group;

public class GroupRepository : GenericRepository<ClassificationGroup>, IGroupRepository
{
    public GroupRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IEnumerable<ClassificationGroup>> GetGroupBySectionId(int SectionId, CancellationToken cancellationToken = default)
    {
        var data = await context
           .ClassificationGroup.AsNoTracking()
           .Where(l => l.SectionId == SectionId)
           .ToListAsync(cancellationToken);
        return data;
    }



}
