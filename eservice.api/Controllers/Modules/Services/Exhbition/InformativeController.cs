using System.Net;
using core.Entities.Services.Exhibition.Informatives.New;
using core.Models.EditServices.Exhibition.LicensingOfficerEditRequest;
using core.Models.services;
using core.Models.services.Exhibition.Informatives;
using core.Models.Services.Exhibition.Informatives.New.WriteModels;
using core.Models.Services.Exhibition.New;
using services.Modules.services.Exhbition.Informatives.New.Commands.AttachCivilDefenseDocument;
using services.Modules.services.Exhbition.Informatives.New.Commands.Create;
using services.Modules.services.Exhbition.Informatives.New.Commands.Migrate;
using services.Modules.services.Exhbition.Informatives.New.Commands.RestartWorkflow;
using services.Modules.services.Exhbition.Informatives.New.Commands.SaveDraft;
using services.Modules.services.Exhbition.Informatives.New.Commands.Update;
using services.Modules.services.Exhbition.Informatives.New.Commands.UpdateInternal;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetById;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetDetailsById;

namespace api.Controllers.Modules.services.Exhbition;

[Route("api/[controller]")]
[ApiController]
public class InformativeController
    : GenericController<Informative, InformativeModel, BaseFilterParams>
{
    public InformativeController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    [AllowAnonymous]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] InformativeModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateInformativeCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("getDetailsById/{id:int}")]
    public async Task<IActionResult> GetDetailsByIdAsync(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetInformativeByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] InformativeModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateInformativeCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    //[Authorize]
    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetInformativeByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveInformativeAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetInformativeDetailsByIdQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("InformativeInternal")]
    public async Task<IActionResult> UpdateInformativeInternal(
        [FromBody, Required] InformativeDetailsModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateInformativeInternalCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPut("civil-defense-document")]
    public async Task<IActionResult> AttachCivilDocumentAsync(
        [FromBody, Required] AttachCivilDefenseDocumentModel model,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(
            await _mediator.Send(
                new AttachInformativeCivilDefenseDocumentCommand(model),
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
            new RestartInformativeWorkflowCommand(requestNumber),
            cancellationToken
        );
        return Ok();
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateWorkshop(
        [FromBody, Required] MigrateInformativeModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateInformativeCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
