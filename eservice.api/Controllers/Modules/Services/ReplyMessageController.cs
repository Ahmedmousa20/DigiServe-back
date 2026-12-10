using System.Net;
using core.Entities.ReplyMessage;
using core.FilterParamsModels.Services.RequestActionLogs;
using core.Models.ReplyMessages;
using services.Modules.services.ReplyMessages.Commands.CreateReplyMessage;
using services.Modules.services.ReplyMessages.Queries.GetLastReplyMessage;

namespace api.Controllers.Modules.Services;

[Route("api/[controller]")]
[ApiController]
public class ReplyMessageController(IMediator mediator)
    : GenericController<ReplyMessage, ReplyMessageModel, RequestActionLogFilterParams>(mediator)
{
    [HttpGet("LastReplyMessage/{requestNumber}")]
    public async Task<IActionResult> GetLastLogByRequestNumber(
        [Required] [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetLastReplyMessageQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
    [Required][FromBody] ReplyMessageModel model,
    CancellationToken cancellationToken = default
)
    {
        var result = await _mediator.Send(new CreateReplyMessageCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
