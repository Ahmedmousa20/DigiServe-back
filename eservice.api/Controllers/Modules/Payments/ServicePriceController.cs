using System.Net;
using api.Filters;
using core.Entities.Payments;
using core.FilterParamsModels.Payments;
using core.Models.Payments;
using services.Modules.Payments.ServicePrices.Commands.Create;
using services.Modules.Payments.ServicePrices.Commands.Update;
using services.Modules.Payments.ServicePrices.Queries.GetById;
using services.Modules.Payments.ServicePrices.Queries.GetByServiceId;
using services.Modules.Payments.ServicePrices.Queries.Paginate;

namespace api.Controllers.Modules.Payments;

[Route("api/[controller]")]
[ApiController]
public class ServicePriceController : GenericController<ServicePrice, WriteServicePriceModel, ServicePriceFilterParams>
{
    public ServicePriceController(IMediator mediator)
        : base(mediator) { }

    [HttpPost(), RoleForType, ApiExplorerSettings(IgnoreApi = true)]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteServicePriceModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new CreateServicePriceCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut(), RoleForType]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] WriteServicePriceModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateServicePriceCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("pagination"), RoleForType]
    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] ServicePriceFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new PaginateServicePricesQuery() { Paging = pagingAndSortingParams },
            cancellationToken
        );

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{id}")]
    public override async Task<IActionResult> Get(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetServicePriceByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("by-service/{fkServiceId:int}")]
    public async Task<IActionResult> GetByServiceId(
        [FromRoute, Required] int fkServiceId,
        [FromQuery] bool isLocal,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetServicePriceByServiceIdQuery(fkServiceId, isLocal), cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
