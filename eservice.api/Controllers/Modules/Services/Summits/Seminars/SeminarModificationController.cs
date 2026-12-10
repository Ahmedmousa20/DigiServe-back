using System.Net;
using core.Entities.Services.Summit.Seminars.Modification;
using core.Models.services;
using core.Models.Services.Summit;
using core.Models.Services.Summit.Seminars.Modification;
using core.Models.Services.Summit.Steps;
using services.Modules.services.Summits.Seminars.Modification.Command.Create;
using services.Modules.services.Summits.Seminars.Modification.Command.Edit.SeminarDate;
using services.Modules.services.Summits.Seminars.Modification.Command.Edit.SeminarModification;
using services.Modules.services.Summits.Seminars.Modification.Command.Edit.SeminarName;
using services.Modules.services.Summits.Seminars.Modification.Command.SaveDraft;
using services.Modules.services.Summits.Seminars.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Summits.Seminars.Modification.Queries.GetDetailsByRequestNumber;
using services.Modules.services.Summits.Seminars.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Summits.Seminars;

[Route("api/seminar-modification")]
[ApiController]
public class SeminarModificationController
    : GenericController<SeminarModification, SeminarModificationCreateModel, BaseFilterParams>
{
    public SeminarModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] SeminarModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateSeminarModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] SeminarModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateSeminarModificationCommand(model);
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
            new GetSeminarModificationByRequestNumberQuery(requestNumber),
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
        var command = new SaveSeminarMotdificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetSeminarModificationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
        string requestNumber,
        [FromBody] SummitUpdateNameRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateSeminarNameCommand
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
        var command = new UpdateSeminarDateCommand { RequestNumber = requestNumber, SeminarDate = request };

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
            new GetSeminarModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
