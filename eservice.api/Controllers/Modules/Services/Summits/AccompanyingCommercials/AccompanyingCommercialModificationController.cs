using System.Net;
using core.Entities.Services.Summit.AccompanyingCommercials.Modification;
using core.Models.services;
using core.Models.Services.Summit;
using core.Models.Services.Summit.AccompanyingCommercials.Modification;
using core.Models.Services.Summit.Steps;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Create;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialDate;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialModification;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.Edit.AccompanyingCommercialName;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Command.SaveDraft;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Summits.AccompanyingCommercials.Modification.Queries.GetDetailsByRequestNumber;
using services.Modules.services.Summits.AccompanyingCommercials.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Summits.AccompanyingCommercials;

[Route("api/accompanying-commercial-modification")]
[ApiController]
public class AccompanyingCommercialModificationController
    : GenericController<
        AccompanyingCommercialModification,
        AccompanyingCommercialModificationCreateModel,
        BaseFilterParams
    >
{
    public AccompanyingCommercialModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] AccompanyingCommercialModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateAccompanyingCommercialModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] AccompanyingCommercialModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateAccompanyingCommercialModificationCommand(model);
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
            new GetAccompanyingCommercialModificationByRequestNumberQuery(requestNumber),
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
        var command = new SaveAccompanyingCommercialMotdificationAsDraftCommand(model);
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
            new GetAccompanyingCommercialModificationDraftQuery(requestNumber),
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
        var command = new UpdateAccompanyingCommercialNameCommand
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
        var command = new UpdateAccompanyingCommercialDateCommand
        {
            RequestNumber = requestNumber,
            AccompanyingCommercialDate = request,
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
            new GetAccompanyingCommercialModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
