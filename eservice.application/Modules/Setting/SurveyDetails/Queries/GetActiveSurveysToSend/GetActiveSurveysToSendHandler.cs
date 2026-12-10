using AutoMapper;
using core.Models.Setting.SurveyDetails;
using infra.Repository.Modules.Setting.SurveyDetails;
using MediatR;

namespace services.Modules.Setting.SurveyDetails.Queries.GetActiveSurveysToSend;

internal sealed class GetActiveSurveysToSendHandler(
    ISurveyRepository surveyRepository,
    IMapper mapper
) : IRequestHandler<GetActiveSurveysToSendQuery, IEnumerable<SurveyModel>>
{
    public async Task<IEnumerable<SurveyModel>> Handle(
        GetActiveSurveysToSendQuery request,
        CancellationToken cancellationToken
    )
    {
        var Surveys = await surveyRepository.FindByConditionAsync(r =>
            r.IsActive == true
            && r.IsSendToAll != true
            && r.Date_From.Value.Date <= DateTime.Now.Date
        );
        var SurveysModels = mapper.Map<List<SurveyModel>>(Surveys);
        return SurveysModels;
    }
}
