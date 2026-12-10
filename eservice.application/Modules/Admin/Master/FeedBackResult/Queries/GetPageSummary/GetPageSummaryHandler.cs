using core.Dtos;
using MediatR;

namespace services.Modules.Admin.Master.FeedBackResult.Queries.GetPageSummary;

internal sealed class GetPageSummaryHandler
    : IRequestHandler<GetPageSummaryQuery, PageFeedbackSummaryDto>
{
    public Task<PageFeedbackSummaryDto> Handle(
        GetPageSummaryQuery request,
        CancellationToken cancellationToken
    ) => throw new NotImplementedException();
}
