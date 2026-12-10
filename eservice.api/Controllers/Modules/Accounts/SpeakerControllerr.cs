using System.Net;
using api.Filters;
using core.Entities.Accounts.Speakers;
using core.Models.Accounts.Speakers.WriteModels;
using services.Modules.Accounts.Speakers.Commands.Register;
using services.Modules.Accounts.Speakers.Commands.Update;
using services.Modules.Accounts.Speakers.Queries.GetByLinkedAccountId;
using services.Modules.Accounts.Speakers.Queries.GetByRequestNumber;
using services.Modules.Accounts.Speakers.Queries.GetBySSN;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/speakers")]
public class SpeakerController : GenericController<Speaker, WriteSpeakerModel, BaseFilterParams>
{
    public SpeakerController(IMediator mediator)
        : base(mediator) { }

    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteSpeakerModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new RegisterSpeakerCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [RoleForType]
    [HttpGet("{phone}/{ssn}")]
    public async Task<IActionResult> GetBySSNAsync(
        [FromRoute] string phone,
        [FromRoute] string ssn,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetSpeakerBySSNQuery(phone, ssn));
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("preview/{linkedAccountId}")]
    public async Task<IActionResult> GetBySSNAsync(
        [FromRoute] int linkedAccountId,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new GetSpeakerByLinkedAccountIdQuery(linkedAccountId)));

    [HttpGet("GetByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumberAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new GetSpeakerByRequestNumberQuery(requestNumber), cancellationToken));

    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute] int linkedAccountId,
        [FromBody, Required] WriteSpeakerModel model,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new UpdateSpeakerCommand(linkedAccountId, model), cancellationToken));
}
