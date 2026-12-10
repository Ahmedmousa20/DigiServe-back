using core.Dtos;
using core.Entities.Master;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Admin.Master;

public interface IFeedBackResultRepository : IGenericRepository<FeedBackResult>
{
    Task<PageFeedbackSummaryDto> GetPageSummaryAsync(
        int pageId,
        CancellationToken cancellationToken = default
    );
}
