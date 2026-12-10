using services.Modules.services.ExceptionLog.Queries.GetAll;

[ApiController]
[Route("api/admin/logs")]
[Authorize(Roles = UserRoles.Internal.Admin)]
public class ExceptionLogsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExceptionLogsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("exceptions")]
    public async Task<IActionResult> GetExceptions([FromQuery] PagingAndSortingParams pagingAndSortingParams)
    {
        var result = await _mediator.Send(new GetExceptionLogsQuery(pagingAndSortingParams));
        return Ok(result);
    }
}
