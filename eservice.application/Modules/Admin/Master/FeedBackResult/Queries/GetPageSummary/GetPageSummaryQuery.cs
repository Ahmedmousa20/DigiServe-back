using core.Dtos;
using MediatR;

namespace services.Modules.Admin.Master.FeedBackResult.Queries.GetPageSummary;

public sealed record GetPageSummaryQuery(int PageId) : IRequest<PageFeedbackSummaryDto>;
