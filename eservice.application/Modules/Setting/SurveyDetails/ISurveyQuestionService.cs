using core.Entities.Setting.SurveyDetails;
using core.FilterParamsModels.Setting.SurveyDetails;
using core.Models.Setting.SurveyDetails;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Setting.SurveyDetails;

public interface ISurveyQuestionService
    : IGenericService<
        SurveyQuestion,
        SurveyQuestionModel,
        IGenericRepository<SurveyQuestion>,
        SurveyQuestionFilterParam
    >
{
    Task GetExistingIds(SurveyModel receivedModel);
}
