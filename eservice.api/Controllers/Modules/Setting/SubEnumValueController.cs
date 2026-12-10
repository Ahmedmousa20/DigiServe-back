using System.Net;
using services.Modules.Setting.SubEnumValues.Queries.List;

namespace api.Controllers.Modules.Setting;

[Route("api/[controller]"), AllowAnonymous]
[ApiController]
public class SubEnumValueController : GenericController<SubEnumValue, SubEnumValueModel, BaseFilterParams>
{
    public SubEnumValueController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("list")]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int? fkEnumValueId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new ListSubEnumValueQuery(fkEnumValueId));
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
