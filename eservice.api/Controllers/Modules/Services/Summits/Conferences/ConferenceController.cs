using System.Net;
using core.Entities.Services.Summit.Conferences.New;
using core.Models.services;
using core.Models.Services.Summit.Conferences;
using core.Models.Services.Summit.Conferences.Modification;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Summits.Conferences.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Summits.Conferences.New.Commands.Create;
using services.Modules.services.Summits.Conferences.New.Commands.SaveDraft;
using services.Modules.services.Summits.Conferences.New.Commands.Update;
using services.Modules.services.Summits.Conferences.New.Commands.UpdateInternal;
using services.Modules.services.Summits.Conferences.New.Queries.GetByRequestNumber;
using services.Modules.services.Summits.Conferences.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Summits.Conferences;

[Route("api/[controller]")]
[ApiController]
public class ConferenceController : GenericController<Conference, CreateConferenceModel, BaseFilterParams>
{
    public ConferenceController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateConferenceModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateConferenceCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateConferenceModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateConferenceCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetConferenceByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(string requestNumber, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetConferenceDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("conference-internal")]
    public async Task<IActionResult> UpdateConferenceInternal(
        [FromBody, Required] ConferenceDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateConferenceInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveConferenceAsDraftCommand(model);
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
                new AttachConferenceCivilDefenseDocumentCommand(model),
                cancellationToken
            )
        );
    }
}
