using System.Net;
using core.Entities.Services.Exhibition.Consumptives.Modification;
using core.Models.services;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Consumptives.Modification;
using core.Models.Services.Exhibition.Consumptives.New.WriteModels.Steps;
using services.Modules.services.Exhbition.Consumptives.Modification.Command.Create;
using services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveDate;
using services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveModification;
using services.Modules.services.Exhbition.Consumptives.Modification.Command.Edit.ConsumptiveName;
using services.Modules.services.Exhbition.Consumptives.Modification.Command.SaveDraft;
using services.Modules.services.Exhbition.Consumptives.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Exhbition.Consumptives.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/Consumptive-modification")]
[ApiController]
public class ConsumptiveModificationController
    : GenericController<ConsumptiveModification, ConsumptiveModificationCreateModel, BaseFilterParams>
{
    public ConsumptiveModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] ConsumptiveModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateConsumptiveModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] ConsumptiveModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateConsumptiveModificationCommand(model);
        var result = await _mediator.Send(command);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetConsumptiveModificationByRequestNumberQuery(requestNumber),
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
        var command = new SaveConsumptiveMotdificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetConsumptiveModificationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
        string requestNumber,
        [FromBody] ExhibitionUpdateNameRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateConsumptiveNameCommand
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
        [FromBody] ConsumptiveDateModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateConsumptiveDateCommand { RequestNumber = requestNumber, ConsumptiveDate = request };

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
            new GetConsumptiveModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
