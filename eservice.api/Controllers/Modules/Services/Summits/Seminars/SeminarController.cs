using System.Net;
using core.Entities.Services.Summit.Seminars.New;
using core.Models.services;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Summit.Seminars;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Summits.Seminars.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Summits.Seminars.New.Commands.Create;
using services.Modules.services.Summits.Seminars.New.Commands.SaveDraft;
using services.Modules.services.Summits.Seminars.New.Commands.Update;
using services.Modules.services.Summits.Seminars.New.Commands.UpdateInternal;
using services.Modules.services.Summits.Seminars.New.Queries.GetByRequestNumber;
using services.Modules.services.Summits.Seminars.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Summits.Seminars;

[Route("api/seminar")]
[ApiController]
public class SeminarController : GenericController<Seminar, CreateSeminarModel, BaseFilterParams>
{
    public SeminarController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateSeminarModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateSeminarCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateSeminarModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateSeminarCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetSeminarByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(string requestNumber, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetSeminarDetailsByRequestNumberQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("accompanying-commercial-internal")]
    public async Task<IActionResult> UpdateSeminarInternal(
        [FromBody, Required] SummitDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateSeminarInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveSeminarAsDraftCommand(model);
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
                new AttachSeminarCivilDefenseDocumentCommand(model),
                cancellationToken
            )
        );
    }
}
