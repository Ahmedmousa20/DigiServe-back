namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/roleactiondefaults")]
public class RoleActionDefaultController(IMediator mediator) : ControllerBase
{
    [HttpGet()]
    public async Task<IActionResult> GetAllByRoleIdAsync(
        [Required][FromQuery] string roleId,
        CancellationToken cancellationToken = default
    ) => Ok(await mediator.Send(new GetAllByRoleIdQuery(roleId), cancellationToken));
}
