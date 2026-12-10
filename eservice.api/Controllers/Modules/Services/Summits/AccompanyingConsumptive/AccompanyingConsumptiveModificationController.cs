using System.Net;
using core.Entities.Services.Summit.AccompanyingConsumptives.Modification;
using core.Models.services;
using core.Models.Services.Summit;
using core.Models.Services.Summit.AccompanyingConsumptives.Modification;
using core.Models.Services.Summit.Steps;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Create;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveDate;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveModification;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.Edit.AccompanyingConsumptiveName;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Command.SaveDraft;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Summits.AccompanyingConsumptives.Modification.Queries.GetDetailsByRequestNumber;
using services.Modules.services.Summits.AccompanyingConsumptives.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Summits.AccompanyingConsumptives;

[Route("api/accompanying-consumptive-modification")]
[ApiController]
public class AccompanyingConsumptiveModificationController
    : GenericController<
        AccompanyingConsumptiveModification,
        AccompanyingConsumptiveModificationCreateModel,
        BaseFilterParams
    >
{
    public AccompanyingConsumptiveModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] AccompanyingConsumptiveModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateAccompanyingConsumptiveModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] AccompanyingConsumptiveModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateAccompanyingConsumptiveModificationCommand(model);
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
            new GetAccompanyingConsumptiveModificationByRequestNumberQuery(requestNumber),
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
        var command = new SaveAccompanyingConsumptiveMotdificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetAccompanyingConsumptiveModificationDraftQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
        string requestNumber,
        [FromBody] SummitUpdateNameRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateAccompanyingConsumptiveNameCommand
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
        [FromBody] SummitDateModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateAccompanyingConsumptiveDateCommand
        {
            RequestNumber = requestNumber,
            AccompanyingConsumptiveDate = request,
        };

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
            new GetAccompanyingConsumptiveModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
