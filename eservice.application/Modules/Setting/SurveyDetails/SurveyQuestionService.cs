using AutoMapper;
using core.Entities.Setting.SurveyDetails;
using core.FilterParamsModels.Setting.SurveyDetails;
using core.Models.Setting.SurveyDetails;
using Infrastructure.Interfaces;
using Services.Generic;

namespace services.Modules.Setting.SurveyDetails;

public class SurveyQuestionService(IGenericRepository<SurveyQuestion> repository, IMapper mapper)
    : GenericService<
        SurveyQuestion,
        SurveyQuestionModel,
        IGenericRepository<SurveyQuestion>,
        SurveyQuestionFilterParam
    >(repository, mapper),
        ISurveyQuestionService
{
    public async Task GetExistingIds(SurveyModel receivedModel)
    {
        var incomingQuestionIds =
            receivedModel.Questions?.Select(q => q.Id).ToList() ?? new List<int>();
        var dbEntities = await _repository.FindByConditionAsync(q =>
            q.FkSurveyId == receivedModel.Id
        );
        var existingIds = dbEntities.Select(q => q.Id).ToList();

        var matchedIds = existingIds.Intersect(incomingQuestionIds).ToList();
        var toDelete = existingIds.Except(incomingQuestionIds).ToList();

        if (toDelete.Any())
        {
            var result = await _repository.FindByConditionAsync(q => toDelete.Contains(q.Id));
            _repository.RemoveRange(result);
        }
    }
}
