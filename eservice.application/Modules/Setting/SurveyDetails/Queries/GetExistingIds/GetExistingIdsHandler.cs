using core.Entities.Setting.SurveyDetails;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Modules.Setting.SurveyDetails.Queries.GetExistingIds;

internal sealed class GetExistingIdsHandler(
    IUnitOfWork unitOfWork,
    IGenericRepository<SurveyQuestion> surveyQuestionRepository
) : IRequestHandler<GetExistingIdsQuery>
{
    public async Task Handle(GetExistingIdsQuery request, CancellationToken cancellationToken)
    {
        var incomingQuestionIds =
            request.Model.Questions?.Select(q => q.Id).ToList() ?? new List<int>();
        var dbEntities = await surveyQuestionRepository.FindByConditionAsync(q =>
            q.FkSurveyId == request.Model.Id
        );
        var existingIds = dbEntities.Select(q => q.Id).ToList();

        var matchedIds = existingIds.Intersect(incomingQuestionIds).ToList();
        var toDelete = existingIds.Except(incomingQuestionIds).ToList();

        if (toDelete.Any())
        {
            var result = await surveyQuestionRepository.FindByConditionAsync(q =>
                toDelete.Contains(q.Id)
            );
            surveyQuestionRepository.RemoveRange(result);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
