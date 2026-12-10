using core.Dtos;
using core.Entities.Setting.SurveyTable;
using Infrastructure.Interfaces;

namespace infra.Repository.Modules.Setting.SurveyDetails;

public interface ISurveyRepository : IGenericRepository<Survey>
{
    Task<IEnumerable<SurveyQuestionStatsDto>> GetQuestionStatsAsync(
        int surveyId,
        DateTime? from = null,
        DateTime? to = null,
        int? filterQuestionId = null
    );
}
