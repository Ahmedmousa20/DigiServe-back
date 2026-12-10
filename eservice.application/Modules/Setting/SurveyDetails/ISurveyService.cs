using core.Dtos;
using core.Entities.Setting.SurveyTable;
using core.FilterParamsModels.Setting.SurveyDetails;
using core.Models.Setting.SurveyDetails;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Setting.SurveyDetails;

public interface ISurveyService
    : IGenericService<Survey, SurveyModel, IGenericRepository<Survey>, SurveyFilterParam>
{
    Task<List<SurveyQuestionStatsDto>> GetQuestionStatsAsync(
        int surveyId,
        DateTime? from = null,
        DateTime? to = null,
        int? filterQuestionId = null
    );
    Task<List<SurveyModel>> GetActiveSurveysToSend();
}
