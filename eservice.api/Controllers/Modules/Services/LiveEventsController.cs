using core.Entities.services;
using core.FilterParamsModels.services;
using core.Models.services;

namespace api.Controllers.Modules.services;

[Route("api/[controller]")]
[ApiController]
public class LiveEventsController(IMediator mediator)
    : GenericController<ApplicationInboxRequest, ApplicantInboxRequestModel, LiveEventFilterParams>(mediator)
{
    [HttpPost("pagination")]
    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] LiveEventFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetOngoingEventsWithPagingQuery(pagingAndSortingParams, model),
            cancellationToken
        );
        return Ok(ApiResponse<PaginatedResult<ApplicantInboxRequestModel>>.Success(result));
    }
}
