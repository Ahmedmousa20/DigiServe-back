using System.Net;
using core.Entities.Services.Summit.AccompanyingCommercials.New;
using core.Models.services;
using core.Models.Services.Summit.AccompanyingCommercial.New;
using core.Models.Services.Summit.Modification;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Create;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.SaveDraft;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.Update;
using services.Modules.services.Summits.AccompanyingCommercials.New.Commands.UpdateInternal;
using services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetByRequestNumber;
using services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/accompanying-commercial")]
[ApiController]
public class AccompanyingCommercialController
    : GenericController<AccompanyingCommercial, CreateAccompanyingCommercialModel, BaseFilterParams>
{
    public AccompanyingCommercialController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateAccompanyingCommercialModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateAccompanyingCommercialCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateAccompanyingCommercialModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateAccompanyingCommercialCommand(model);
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
            new GetAccompanyingCommercialByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(string requestNumber, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetAccompanyingCommercialDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("accompanying-commercial-internal")]
    public async Task<IActionResult> UpdateAccompanyingCommercialInternal(
        [FromBody, Required] SummitDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateAccompanyingCommercialInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveAccompanyingCommercialAsDraftCommand(model);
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
                new AttachAccompanyingCommercialCivilDefenseDocumentCommand(model),
                cancellationToken
            )
        );
    }
}
