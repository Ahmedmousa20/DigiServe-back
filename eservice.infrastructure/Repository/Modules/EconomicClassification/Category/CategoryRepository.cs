

using core.Entities.EconomicClassification;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace infra.Repository.Modules.EconomicClassification.Group;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IReadOnlyList<Category>> GetCategoryByGroupId(int groupId, CancellationToken cancellationToken = default)
    {
        var data = await context
        .Categories.AsNoTracking()
        .Where(l => l.FKClassificationGroupId == groupId)
        .ToListAsync(cancellationToken);

        return data;
    }



}
