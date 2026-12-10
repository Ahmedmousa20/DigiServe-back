namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/event-types")]
public class EventTypesController(IEventTypeService service)
    : GenericBaseController<EventType, EventTypeModel, IEventTypeService, EventTypeFilterParams>(service)
{
    readonly IEventTypeService _service = service;

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Post([FromBody] EventTypeModel dto)
    {
        return await base.Post(dto);
    }

    public override async Task<ActionResult<IEnumerable<EventTypeModel>>> Get()
    {
        IEnumerable<EventTypeModel> dtos = await _service.GetActiveEventTypes();
        var response = new ApiResponse((int)StatusCodeValue.Success, data: dtos);
        return Ok(response);
    }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Put([FromBody] EventTypeModel dto)
    {
        return await base.Put(dto);
    }
}
