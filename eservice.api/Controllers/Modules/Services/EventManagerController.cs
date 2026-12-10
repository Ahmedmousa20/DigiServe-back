using System.Net;
using api.Filters;
using core.Entities.Services;
using core.Models.services;
using services.Modules.services.EventManagers.Commands.Create;
using services.Modules.services.EventManagers.Commands.Update;
using services.Modules.services.EventManagers.Queries.GetById;
using services.Modules.services.EventManagers.Queries.List;

namespace api.Controllers.Modules.Services;

[Route("api/[controller]")]
[ApiController]
[RoleForType]
public class EventManagerController : GenericController<EventManager, CreateOrUpdateEventManagerModel, BaseFilterParams>
{
    public EventManagerController(IMediator mediator)
        : base(mediator) { }

    [RoleForType]
    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateOrUpdateEventManagerModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new CreateEventManagerCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [RoleForType]
    [HttpGet("{id:int}")]
    public override async Task<IActionResult> Get(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetEventManagerByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateOrUpdateEventManagerModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateEventManagerCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("list")]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new ListEventManagersQuery(), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
