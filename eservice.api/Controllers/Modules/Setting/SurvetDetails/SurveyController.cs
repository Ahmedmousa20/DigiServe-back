using core.Dtos;
using services.Modules.Setting.SurveyDetails.Queries.GetExistingIds;
using services.Modules.Setting.SurveyDetails.Queries.GetQuestionStats;

namespace api.Controllers.Modules.Setting.SurvetDetails;

[Route("api/survey")]
[ApiController]
public class SurveyController : GenericController<Survey, SurveyModel, SurveyFilterParam>
{
    public SurveyController(IMediator mediator)
        : base(mediator) { }

    //    // Get incoming question IDs from DTO
    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody] SurveyModel dto,
        CancellationToken cancellationToken = default
    )
    {
        if (dto == null || dto.Id == 0)
            return BadRequest("Invalid survey model");
        // Clean up SurveyQuestions before updating
        await _mediator.Send(new GetExistingIdsQuery(dto), cancellationToken);
        // Now update Survey + Questions
        return await base.PutAsync(dto, cancellationToken);
    }

    [HttpGet("{surveyId}/question/stats")]
    public async Task<ActionResult<List<SurveyQuestionStatsDto>>> GetQuestionStats(
        [Required] [FromRoute] int surveyId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int? filterQuestionId,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(
            await _mediator.Send(new GetQuestionStatsQuery(surveyId, from, to, filterQuestionId))
        );
    }
}
