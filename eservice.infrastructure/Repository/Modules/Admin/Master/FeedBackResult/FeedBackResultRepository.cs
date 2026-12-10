using core.Dtos;
using core.Entities.Master;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Admin.Master;

public sealed class FeedBackResultRepository
    : GenericRepository<FeedBackResult>,
        IFeedBackResultRepository
{
    public FeedBackResultRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<PageFeedbackSummaryDto> GetPageSummaryAsync(
        int pageId,
        CancellationToken cancellationToken = default
    )
    {
        int topN = 3;

        var pageInfo = await context
            .EnumValues.AsNoTracking()
            .Where(ev => ev.Id == pageId && ev.FkEnumMainId == (int)MAIN_ENUM.FEEDBACK_PAGE)
            .Select(ev => new
            {
                ev.Id,
                ev.Name,
                ev.NameAr,
            })
            .FirstOrDefaultAsync();

        // Base feedback query for the page
        var pageFeedback = context.FeedBackResult.AsNoTracking().Where(r => r.PageId == pageId);

        // Totals (helpful vs non-helpful)
        var totals = await pageFeedback
            .GroupBy(r => r.IsHelpful)
            .Select(g => new { IsHelpful = g.Key, Count = g.Count() })
            .ToListAsync();

        var helpfulCount = totals.FirstOrDefault(t => t.IsHelpful)?.Count ?? 0;
        var nonHelpfulCount = totals.FirstOrDefault(t => t.IsHelpful == false)?.Count ?? 0;

        // Top N helpful reasons (FkEnumMainId = 4)
        var topHelpful = await (
            from qc in context.FeedBackQuestionChecked.AsNoTracking()
            join r in pageFeedback on qc.FeedBackResultId equals r.Id
            join q in context.EnumValues.AsNoTracking() on qc.QuestionId equals q.Id
            where
                r.IsHelpful == true
                && q.FkEnumMainId == (int)MAIN_ENUM.POSITIVE_FEEDBACK
                && r.PageId == pageId
            group q by new
            {
                qc.QuestionId,
                q.Name,
                q.NameAr,
            } into g
            orderby g.Count() descending, g.Key.QuestionId
            select new ReasonCountDto
            {
                QuestionId = g.Key.QuestionId,
                Name = g.Key.Name,
                NameAr = g.Key.NameAr,
                Count = g.Count(),
            }
        )
            .Take(topN)
            .ToListAsync();

        // Top N non-helpful reasons (FkEnumMainId = 5)
        var topNonHelpful = await (
            from qc in context.FeedBackQuestionChecked.AsNoTracking()
            join r in pageFeedback on qc.FeedBackResultId equals r.Id
            join q in context.EnumValues.AsNoTracking() on qc.QuestionId equals q.Id
            where
                r.IsHelpful == false
                && q.FkEnumMainId == (int)MAIN_ENUM.NEGATIVE_FEEDBACK
                && r.PageId == pageId
            group q by new
            {
                qc.QuestionId,
                q.Name,
                q.NameAr,
            } into g
            orderby g.Count() descending, g.Key.QuestionId
            select new ReasonCountDto
            {
                QuestionId = g.Key.QuestionId,
                Name = g.Key.Name,
                NameAr = g.Key.NameAr,
                Count = g.Count(),
            }
        )
            .Take(topN)
            .ToListAsync();

        return new PageFeedbackSummaryDto
        {
            PageId = pageId,
            HelpfulCount = helpfulCount,
            NonHelpfulCount = nonHelpfulCount,
            TopHelpfulReasons = topHelpful,
            TopNonHelpfulReasons = topNonHelpful,
        };
    }
}
