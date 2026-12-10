using core.Entities.EconomicClassification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.EconomicClassification.Group;

public interface IGroupRepository : IGenericRepository<ClassificationGroup>
{
    public Task<IEnumerable<ClassificationGroup>> GetGroupBySectionId(
        int SectionId,
        CancellationToken cancellationToken = default
    );


    // public Task<IEnumerable<Category>> GetCategoryByGroupId(
    //    int GroupId,
    //    CancellationToken cancellationToken = default
    //);

}
