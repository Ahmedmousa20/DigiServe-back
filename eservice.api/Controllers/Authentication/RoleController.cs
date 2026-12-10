using core.FilterParamsModels.Auth;
using services.Modules.Authentication.Queries.GetRolesByIds;

namespace api.Controllers.Authentication;

[Route("api/role")]
[ApiController]
public sealed class RoleController : GenericController<ApplicationRole, RoleModel, RoleFilterParams>
{
    public RoleController(IMediator mediator)
        : base(mediator) { }

    [ApiExplorerSettings(IgnoreApi = true)]
    public override Task<IActionResult> PostAsync(
        [FromBody, Required] RoleModel model,
        CancellationToken cancellationToken = default
    ) => base.PostAsync(model, cancellationToken);

    [ApiExplorerSettings(IgnoreApi = true)]
    public override Task<IActionResult> Delete(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    ) => base.Delete(id, cancellationToken);

    [AllowAnonymous]
    [HttpGet("ids")]
    public async Task<IActionResult> GetByIds(
        [FromQuery] List<string> ids,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(new GetRolesByIdsQuery(ids), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }
}
