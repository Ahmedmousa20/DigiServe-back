using System.Net;
using core.Entities.Services.Exhibition.Commercials.Modification;
using core.Models.services;
using core.Models.Services.Exhibition.Commercials.Modification;
using core.Models.Services.Exhibition.Commercials.New.WriteModels.Steps;
using services.Modules.services.Exhbition.Commercials.Modification.Command.Create;
using services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialDate;
using services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialModification;
using services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialName;
using services.Modules.services.Exhbition.Commercials.Modification.Command.SaveDraft;
using services.Modules.services.Exhbition.Commercials.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Exhbition.Commercials.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/commercial-modification")]
[ApiController]
public class CommercialModificationController
    : GenericController<CommercialModification, CommercialModificationCreateModel, BaseFilterParams>
{
    public CommercialModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] CommercialModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateCommercialModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CommercialModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateCommercialModificationCommand(model);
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
            new GetCommercialModificationByRequestNumberQuery(requestNumber),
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
        var command = new SaveCommercialMotdificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetCommercialModificationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
        string requestNumber,
        [FromBody] ExhibitionUpdateNameRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateCommercialNameCommand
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
        [FromBody] CommercialDateModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateCommercialDateCommand { RequestNumber = requestNumber, CommercialDate = request };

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
            new GetCommercialModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
