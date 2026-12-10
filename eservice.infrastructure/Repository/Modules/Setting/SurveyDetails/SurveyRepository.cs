using core.Dtos;
using core.Entities.Setting.SurveyTable;
using Infrastructure.Persistence.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using static core.Enum.Enum;

namespace infra.Repository.Modules.Setting.SurveyDetails;

public sealed class SurveyRepository : GenericRepository<Survey>, ISurveyRepository
{
    public SurveyRepository(ApplicationDBContext context)
        : base(context) { }

    public async Task<IEnumerable<SurveyQuestionStatsDto>> GetQuestionStatsAsync(
        int surveyId,
        DateTime? from = null,
        DateTime? to = null,
        int? filterQuestionId = null
    )
    {
        DateTime? fromStart = from?.Date;
        DateTime? toExclusive = to?.Date.AddDays(1);

        return await context
            .SurveyQuestion.Where(q => q.FkSurveyId == surveyId)
            .AsNoTracking()
            .Select(q => new SurveyQuestionStatsDto
            {
                SurveyQuestionId = q.Id,
                Question_Ar = q.Question_Ar,
                Question_En = q.Question_En,
                FirstValue_Ar = q.FirstValue_Ar,
                FirstValue_En = q.FirstValue_En,
                SecondValue_Ar = q.SecondValue_Ar,
                SecondValue_En = q.SecondValue_En,
                ThirdValue_Ar = q.ThirdValue_Ar,
                ThirdValue_En = q.ThirdValue_En,

                TotalAnswers = q
                    .SurveyResults.Where(r =>
                        (filterQuestionId.HasValue && q.Id == filterQuestionId.Value)
                            ? (!fromStart.HasValue || r.CreationDate.Date >= fromStart)
                                && (!toExclusive.HasValue || r.CreationDate.Date < toExclusive)
                            : true
                    )
                    .Count(),
                NumberOfFirstAnswers = q
                    .SurveyResults.Where(r => r.FkAnswerNumberId == (int)ENUM_VALUE.FIRST_ANSWER)
                    .Where(r =>
                        (filterQuestionId.HasValue && q.Id == filterQuestionId.Value)
                            ? (!fromStart.HasValue || r.CreationDate.Date >= fromStart)
                                && (!toExclusive.HasValue || r.CreationDate.Date < toExclusive)
                            : true
                    )
                    .Count(),
                NumberOfSecondAnswers = q
                    .SurveyResults.Where(r => r.FkAnswerNumberId == (int)ENUM_VALUE.SECOND_ANSWER)
                    .Where(r =>
                        (filterQuestionId.HasValue && q.Id == filterQuestionId.Value)
                            ? (!fromStart.HasValue || r.CreationDate.Date >= fromStart)
                                && (!toExclusive.HasValue || r.CreationDate.Date < toExclusive)
                            : true
                    )
                    .Count(),
                NumberOfThirdAnswers = q
                    .SurveyResults.Where(r => r.FkAnswerNumberId == (int)ENUM_VALUE.THIRD_ANSWER)
                    .Where(r =>
                        (filterQuestionId.HasValue && q.Id == filterQuestionId.Value)
                            ? (!fromStart.HasValue || r.CreationDate.Date >= fromStart)
                                && (!toExclusive.HasValue || r.CreationDate.Date < toExclusive)
                            : true
                    )
                    .Count(),
            })
            .ToListAsync();
    }
}
