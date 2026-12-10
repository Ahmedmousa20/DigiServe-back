using core.FilterParamsModels.Auth;
using core.Models.Auth;
using services.Modules.Authentication.Query;

namespace api.Controllers.Authentication;

[ApiController]
[Route("api/users")]
public class UserRolesController(IMediator mediator)
    : GenericController<ApplicationUser, applicationUserModel, UserRolesFilterParams>(mediator)
{
    [HttpGet("GetUsersByRoleId")]
    public async Task<IActionResult> GetRateStatistics(string? RoleId, CancellationToken cancellationToken = default)
    {
        var stats = await _mediator.Send(new GetUserByRoleIdQuery(RoleId), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: stats));
    }
}
