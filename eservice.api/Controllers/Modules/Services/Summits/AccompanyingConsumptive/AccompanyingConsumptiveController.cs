using System.Net;
using core.Entities.Services.Summit.AccompanyingConsumptives.New;
using core.Models.services;
using core.Models.Services.Summit.AccompanyingConsumptives;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.Create;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.SaveDraft;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.Update;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Commands.UpdateInternal;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetByRequestNumber;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/accompanying-consumptive")]
[ApiController]
public class AccompanyingConsumptiveController
    : GenericController<AccompanyingConsumptive, CreateAccompanyingConsumptiveModel, BaseFilterParams>
{
    public AccompanyingConsumptiveController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateAccompanyingConsumptiveModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateAccompanyingConsumptiveCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateAccompanyingConsumptiveModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateAccompanyingConsumptiveCommand(model);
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
            new GetAccompanyingConsumptiveByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(string requestNumber, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAccompanyingConsumptiveDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("accompanying-consumptive-internal")]
    public async Task<IActionResult> UpdateAccompanyingConsumptiveInternal(
        [FromBody, Required] SummitDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateAccompanyingConsumptiveInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveAccompanyingConsumptiveAsDraftCommand(model);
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
                new AttachAccompanyingConsumptiveCivilDefenseDocumentCommand(model),
                cancellationToken
            )
        );
    }
}
