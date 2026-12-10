using core.Models.Setting.SurveyDetails;
using MediatR;

namespace services.Modules.Setting.SurveyDetails.Queries.GetActiveSurveysToSend;

public sealed class GetActiveSurveysToSendQuery : IRequest<IEnumerable<SurveyModel>>;
