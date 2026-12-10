using core.Models.Admin.Master;
using services.Modules.Admin.Master.Service.Query;
using ServiceTable = core.Entities.Master.Service;

namespace api.Controllers.Modules.Master;

[Route("api/service-entity-type")]
[ApiController]
public class ServiceController : GenericController<ServiceTable, ServiceModel, BaseFilterParams>
{
    public ServiceController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("ServiceWithItsSubservicesAndEntityType")]
    [AllowAnonymous]
    public async Task<IActionResult> GetServiceWithItsSubservicesAndEntityType(
        CancellationToken cancellationToken = default
    )
    {
        var dto = await _mediator.Send(new GetServiceWithItsSubservicesAndEntityTypeQuery(), cancellationToken);
        var response = new ApiResponse((int)StatusCodeValue.Success, data: dto);

        return Ok(response);
    }

    [HttpGet("SupportServiceByEntityTypeId")]
    [AllowAnonymous]
    public async Task<IActionResult> SupportServiceByEntityTypeId(
        int FkEntityTypeId,
        CancellationToken cancellationToken = default
    )
    {
        var dto = await _mediator.Send(new GetSupportServiceByEntityTypeIdQuery(FkEntityTypeId), cancellationToken);
        var response = new ApiResponse((int)StatusCodeValue.Success, data: dto);
        return Ok(response);
    }
}
