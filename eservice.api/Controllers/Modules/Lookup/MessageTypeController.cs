namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/message-types")]
public class MessageTypesController
    : GenericBaseController<MessageType, MessageTypeModel, IMessageTypeService, MessageTypeFilterParams>
{
    private readonly IMessageTypeService _service;

    public MessageTypesController(IMessageTypeService service)
        : base(service)
    {
        _service = service;
    }

    //   [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Post([FromBody] MessageTypeModel dto)
    {
        return await base.Post(dto);
    }

    public override async Task<ActionResult<IEnumerable<MessageTypeModel>>> Get()
    {
        var dtos = await _service.GetActiveMessgaeTypes();
        var response = new ApiResponse((int)StatusCodeValue.Success, data: dtos);
        return Ok(response);
    }

    //[Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Put([FromBody] MessageTypeModel dto)
    {
        //if (dto == null || string.IsNullOrWhiteSpace(dto.MessageTypeE))
        //{
        //    return BadRequest("MessageCode is required.");
        //}

        //// Get all records from DB
        //var dataRetrieved = await _service.GetAllAsync();

        //// Check if MessageCode already exists (case-insensitive)
        //var exists = dataRetrieved.Any(x => x.MessageCode.Equals(dto.MessageCode, StringComparison.OrdinalIgnoreCase));

        //if (exists)
        //{
        //    return Conflict($"MessageTypeE '{dto.MessageCode}' already exists."); // 409 Conflict
        //}

        return await base.Put(dto);
    }
}
