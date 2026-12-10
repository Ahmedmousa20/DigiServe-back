using core.Dtos;
using services.Modules.Admin.Master.FeedBackResult.Queries.GetPageSummary;

namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/feedback-result")]
public class FeedBackResultController
    : GenericController<FeedBackResult, FeedBackResultModel, FeedBackResultFilterParams>
{
    public FeedBackResultController(IMediator mediator)
        : base(mediator) { }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] FeedBackResultModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto, cancellationToken);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PutAsync(
        [FromBody] FeedBackResultModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto, cancellationToken);
    }

    [HttpGet("summary/{pageId}")]
    public async Task<ActionResult<PageFeedbackSummaryDto>> GetPageSummary(
        [Required][FromRoute] int pageId,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new GetPageSummaryQuery(pageId), cancellationToken));
}
