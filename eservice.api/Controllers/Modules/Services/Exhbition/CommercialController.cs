using System.Net;
using core.Entities.Services.Exhibition.Commercials.New;
using core.Models.services;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.WriteModels;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Exhbition.Commercials.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Exhbition.Commercials.New.Commands.Create;
using services.Modules.services.Exhbition.Commercials.New.Commands.Migrate;
using services.Modules.services.Exhbition.Commercials.New.Commands.RestartWorkflow;
using services.Modules.services.Exhbition.Commercials.New.Commands.SaveDraft;
using services.Modules.services.Exhbition.Commercials.New.Commands.Update;
using services.Modules.services.Exhbition.Commercials.New.Commands.UpdateInternal;
using services.Modules.services.Exhbition.Commercials.New.Queries.GetByRequestNumber;
using services.Modules.services.Exhbition.Commercials.New.Queries.GetDetailsByRequestNumber;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/[controller]")]
[ApiController]
public class CommercialController
    : GenericController<Commercial, CreateCommercialModel, BaseFilterParams>
{
    public CommercialController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateCommercialModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateCommercialCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateCommercialModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateCommercialCommand(model);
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
            new GetCommercialByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetCommercialDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("commercialInternal")]
    public async Task<IActionResult> UpdateCommercialInternal(
        [FromBody, Required] CommercialDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateCommercialInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveCommercialAsDraftCommand(model);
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
                new AttachCommercialCivilDefenseDocumentCommand(model),
                cancellationToken
            )
        );
    }

    [HttpPut("restart-workflow/{requestNumber}"), AllowAnonymous]
    public async Task<IActionResult> RestartWorkFlowAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(
            new RestartCommercialWorkflowCommand(requestNumber),
            cancellationToken
        );
        return Ok();
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateWorkshop(
        [FromBody, Required] MigrateCommercialModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateCommercialCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
