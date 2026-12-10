using services.Modules.Admin.Master.Commands;

namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/feedback")]
[ApiExplorerSettings(IgnoreApi = true)]
public class FeedBackController : GenericController<FeedBack, FeedBackModel, FeedBackFilterParams>
{
    public FeedBackController(IMediator mediator)
        : base(mediator) { }

    private readonly IMapper _mapper;

    [ApiExplorerSettings(IgnoreApi = false)]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        return await base.GetAll(cancellationToken);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    [ApiExplorerSettings(IgnoreApi = false)] // <-- explicitly show this one
    public override async Task<IActionResult> PutAsync(
        [FromBody] FeedBackModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto);
    }

    [ApiExplorerSettings(IgnoreApi = false)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] FeedBackModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto);
    }

    [ApiExplorerSettings(IgnoreApi = false)]
    [HttpPost]
    [Route("bulk")]
    public async Task<ActionResult> SaveBulk(
        [FromBody] List<FeedBackModel> feedBack,
        CancellationToken cancellationToken = default
    )
    {
        var dto = await _mediator.Send(new CreateBulkFeedBackCommand(feedBack), cancellationToken);
        if (dto == null)
        {
            return NotFound();
        }
        return Ok(dto);
    }
}
