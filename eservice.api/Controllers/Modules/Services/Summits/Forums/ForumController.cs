using System.Net;
using core.Entities.Services.Summit.Forums.New;
using core.Models.services;
using core.Models.Services.Summit.Forums;
using core.Models.Services.Summit.Forums.Modification;
using services.Modules.services.Summits.Forums.New.Queries.GetByRequestNumber;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Summits.Forums.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Summits.Forums.New.Commands.Create;
using services.Modules.services.Summits.Forums.New.Commands.SaveDraft;
using services.Modules.services.Summits.Forums.New.Commands.Update;
using services.Modules.services.Summits.Forums.New.Commands.UpdateInternal;
using services.Modules.services.Summits.Forums.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Summits;

[Route("api/[controller]")]
[ApiController]
public class ForumController : GenericController<Forum, CreateForumModel, BaseFilterParams>
{
    public ForumController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateForumModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateForumCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateForumModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateForumCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetForumByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(string requestNumber, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetForumDetailsByRequestNumberQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("forum-internal")]
    public async Task<IActionResult> UpdateForumInternal(
        [FromBody, Required] ForumDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateForumInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveForumAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpPut("civil-defense-document")]
    public async Task<IActionResult> AttachCivilDocumentAsync(
        [FromBody, Required] AttachCivilDefenseDocumentModel model,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(
            await _mediator.Send(
                new AttachForumCivilDefenseDocumentCommand(model),
                cancellationToken
            )
        );
    }
}
