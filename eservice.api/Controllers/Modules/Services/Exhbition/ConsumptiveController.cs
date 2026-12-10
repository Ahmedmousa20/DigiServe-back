using System.Net;
using core.Entities.Services.Exhibition.Consumptives.New;
using core.Models.services;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Exhbition.Consumptives.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Exhbition.Consumptives.New.Commands.Create;
using services.Modules.services.Exhbition.Consumptives.New.Commands.Migrate;
using services.Modules.services.Exhbition.Consumptives.New.Commands.SaveDraft;
using services.Modules.services.Exhbition.Consumptives.New.Commands.Update;
using services.Modules.services.Exhbition.Consumptives.New.Commands.UpdateInternal;
using services.Modules.services.Exhbition.Consumptives.New.Queries.GetByRequestNumber;
using services.Modules.services.Exhbition.Consumptives.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/[controller]")]
[ApiController]
public class ConsumptiveController : GenericController<Consumptive, CreateConsumptiveModel, BaseFilterParams>
{
    public ConsumptiveController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateConsumptiveModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateConsumptiveCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateConsumptiveModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateConsumptiveCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetConsumptiveByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(string requestNumber, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetConsumptiveDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("ConsumptiveInternal")]
    public async Task<IActionResult> UpdateConsumptiveInternal(
        [FromBody, Required] ConsumptiveDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateConsumptiveInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveConsumptiveAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpPut("civil-defense-document")]
    public async Task<IActionResult> AttachCivilDocumentAsync(
        [FromBody, Required] AttachCivilDefenseDocumentModel model,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(await _mediator.Send(new AttachConsumptiveCivilDefenseDocumentCommand(model), cancellationToken));
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateWorkshop(
        [FromBody, Required] MigrateConsumptiveModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateConsumptiveCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
