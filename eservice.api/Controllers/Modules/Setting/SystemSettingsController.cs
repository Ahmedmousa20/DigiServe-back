using System.Net;
using services.Modules.Setting.SystemSetting.GetByTypeId;
using services.Modules.Setting.SystemSetting.Queries.GetWithPaging;

namespace api.Controllers.Modules.Setting;

[Route("api/[controller]")]
[ApiController]
public class SystemSettingsController(IMediator mediator)
    : GenericController<SystemSetting, SystemSettingModel, SystemSettingFilterParams>(mediator)
{
    [HttpGet("by-type/{typeId:int}")]
    public async Task<IActionResult> GetByType(int typeId)
    {
        var result = await _mediator.Send(new GetSystemSettingsByTypeIdQuery(typeId));
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] SystemSettingFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetSystemSettingsWithPagingQuery(model, pagingAndSortingParams));

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
