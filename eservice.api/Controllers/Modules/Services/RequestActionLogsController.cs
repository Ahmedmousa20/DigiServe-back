using System.Net;
using api.Filters;
using core.Entities.Services;
using core.FilterParamsModels.Services.RequestActionLogs;
using core.Models.Services.RequestActionLogs;
using services.Modules.services.RequestActionLogs.Queries.GetAll;
using services.Modules.services.RequestActionLogs.Queries.GetLastLogByRequestNumber;
using services.Modules.services.RequestActionLogs.Queries.GetLastLogForApplicantByRequestNumber;

namespace api.Controllers.Modules.Services;

[Route("api/[controller]")]
[ApiController]
public class RequestActionLogsController(IMediator mediator)
    : GenericController<RequestActionLog, RequestActionLogModel, RequestActionLogFilterParams>(mediator)
{
    [RoleForType]
    [HttpPost("pagination")]
    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] RequestActionLogFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetAllRequestActionLogQuery(pagingAndSortingParams, model),
            cancellationToken
        );
        return Ok(ApiResponse<PaginatedResult<RequestActionLogModel>>.Success(result));
    }

    [HttpGet("LastLogByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetLastLogByRequestNumber(
        [Required] [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetLastLogByRequestNumberQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("lastLogForApplicantByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetLastLogForApplicantByRequestNumber(
        [Required] [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetLastLogForApplicantByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
