using System.Net;
using core.Entities.Services.Summit.Forums.Modification;
using core.Models.Services.Summit;
using core.Models.Services.Summit.Forums.Modification;
using core.Models.Services.Summit.Steps;
using services.Modules.services.Summits.Forums.Modification.Command.Create;
using services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumDate;
using services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumModificationHandler;
using services.Modules.services.Summits.Forums.Modification.Command.Edit.ForumName;
using services.Modules.services.Summits.Forums.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Summits.Forums.Modification.Queries.GetDetailsByRequestNumber;
using services.Modules.services.Summits.Forums.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Summits.Forums;

[Route("api/Forum-modification")]
[ApiController]
public class ForumModificationController : GenericController<ForumModification, ForumModificationCreateModel, BaseFilterParams>
{

    public ForumModificationController(IMediator mediator)
        : base(mediator) { }


    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] ForumModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateForumModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] ForumModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateForumModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
       [FromRoute, Required] string requestNumber,
       CancellationToken cancellationToken = default
   )
    {
        var data = await _mediator.Send(
            new GetForumModificationByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }


    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetForumModificationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
       string requestNumber,
       [FromBody] SummitUpdateNameRequestModel request,
       CancellationToken cancellationToken
   )
    {
        var command = new UpdateForumNameCommand
        {
            RequestNumber = requestNumber,
            NameAr = request.NameAr,
            NameEn = request.NameEn,
            ShortName = request.ShortName,
        };

        await _mediator.Send(command, cancellationToken);

        return Ok(new { message = "Name updated successfully" });
    }

    [HttpPatch("{requestNumber}/date")]
    public async Task<IActionResult> UpdateDate(
        string requestNumber,
        [FromBody] SummitDateModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateForumDateCommand { RequestNumber = requestNumber, ForumDate = request };

        await _mediator.Send(command, cancellationToken);

        return Ok(new { message = "Date updated successfully" });
    }


    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetdetailsByRequestNumber(
       [FromRoute, Required] string requestNumber,
       CancellationToken cancellationToken = default
   )
    {
        var data = await _mediator.Send(
            new GetForumModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
