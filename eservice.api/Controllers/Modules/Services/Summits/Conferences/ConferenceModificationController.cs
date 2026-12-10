using System.Net;
using core.Entities.Services.Summit.Conferences.Modification;
using core.Models.services;
using core.Models.Services.Summit;
using core.Models.Services.Summit.Conferences.Modification;
using core.Models.Services.Summit.Steps;
using services.Modules.services.Summits.Conferences.Modification.Command.Create;
using services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceDate;
using services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceModificationHandler;
using services.Modules.services.Summits.Conferences.Modification.Command.Edit.ConferenceName;
using services.Modules.services.Summits.Conferences.Modification.Command.SaveDraft;
using services.Modules.services.Summits.Conferences.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Summits.Conferences.Modification.Queries.GetDetailsByRequestNumber;
using services.Modules.services.Summits.Conferences.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Summits.Conferences;

[Route("api/Conference-modification")]
[ApiController]
public class ConferenceModificationController
    : GenericController<ConferenceModification, ConferenceModificationCreateModel, BaseFilterParams>
{
    public ConferenceModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] ConferenceModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateConferenceModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] ConferenceModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateConferenceModificationCommand(model);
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
            new GetConferenceModificationByRequestNumberQuery(requestNumber),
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
        var command = new SaveConferenceMotdificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetConferenceModificationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
        string requestNumber,
        [FromBody] SummitUpdateNameRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateConferenceNameCommand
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
        var command = new UpdateConferenceDateCommand { RequestNumber = requestNumber, ConferenceDate = request };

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
            new GetConferenceModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
