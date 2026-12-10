namespace api.Controllers.Modules.Setting.SurvetDetails;

[Route("api/survey_question")]
[ApiController]
public class SurveyQuestionController
    : GenericController<SurveyQuestion, SurveyQuestionModel, SurveyQuestionFilterParam>
{
    public SurveyQuestionController(IMediator mediator)
        : base(mediator) { }
}
