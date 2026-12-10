using services.Modules.Setting.GetEnumValueByFk;

namespace api.Controllers.Modules.Setting;

[Route("api/enum_value"), AllowAnonymous]
[ApiController]
public class EnumValuesController : GenericController<EnumValue, EnumValueModel, BaseFilterParams>
{
    public EnumValuesController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("GetEnumValueByFkEnumMain")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEnumValueByFkEnumMain(
        int FkEnumMain,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetEnumValueByFkQuery(FkEnumMain), cancellationToken);

        return Ok(ApiResponse<IEnumerable<EnumValueModel>>.Success(result));
    }
}
