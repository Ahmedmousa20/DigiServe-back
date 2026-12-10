using core.Entities.EconomicClassification;
using Infrastructure.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IReadOnlyList<Category>> GetCategoryByGroupId(
        int groupId,
        CancellationToken cancellationToken = default
    );
}
