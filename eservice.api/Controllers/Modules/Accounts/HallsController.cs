using System.Net;
using core.Entities.Accounts.CapabilitiesHeadquarters.Halls;
using core.FilterParamsModels.Accounts.Halls;
using core.Models.Accounts.CapabilitiesHeadquarters.Halls;
using services.Modules.Accounts.Halls.Queries.Paginate;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/halls")]
public sealed class HallsController : GenericController<Hall, HallModel, HallFilterParams>
{
    public HallsController(IMediator mediator)
        : base(mediator) { }

    [AllowAnonymous]
    [HttpGet("list")]
    public async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromQuery] HallFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new ListHallsQuery(pagingAndSortingParams, model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
