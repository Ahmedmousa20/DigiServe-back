using core.Dtos;
using MediatR;

namespace services.Modules.Setting.SurveyDetails.Queries.GetQuestionStats;

public sealed record GetQuestionStatsQuery(
    int SurveyId,
    DateTime? From,
    DateTime? To,
    int? FilterQuestionId
) : IRequest<IEnumerable<SurveyQuestionStatsDto>>;
