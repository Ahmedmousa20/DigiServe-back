using core.Entities.Services.Summit.Forums.Modification;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Services.Summits.Forums.Modification;

public interface IForumModificationRepository : IGenericRepository<ForumModification>
{
    Task<ForumModification> GetByRequestNumber(string requestNumber, CancellationToken cancellationToken = default);
    Task<ForumModification> GetByRequestNumberForCalculateInvoiceAmountAsync(
        string requestNumber,
        CancellationToken cancellationToken
    );
}
