using AutoMapper;
using core.Dtos;
using infra.Repository.Modules.Setting.SurveyDetails;
using MediatR;

namespace services.Modules.Setting.SurveyDetails.Queries.GetQuestionStats;

internal sealed class GetQuestionStatsHandler(ISurveyRepository surveyRepository, IMapper mapper)
    : IRequestHandler<GetQuestionStatsQuery, IEnumerable<SurveyQuestionStatsDto>>
{
    public async Task<IEnumerable<SurveyQuestionStatsDto>> Handle(
        GetQuestionStatsQuery request,
        CancellationToken cancellationToken
    )
    {
        var survies = await surveyRepository.GetQuestionStatsAsync(
            request.SurveyId,
            request.From,
            request.To,
            request.FilterQuestionId
        );
        return mapper.Map<IEnumerable<SurveyQuestionStatsDto>>(survies);
    }
}
