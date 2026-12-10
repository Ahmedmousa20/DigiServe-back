using System.Net;
using core.Entities.Services.Exhibition.Informatives.Modification;
using core.Models.services;
using core.Models.Services.Exhibition.Informatives.Modification;
using core.Models.services.Exhibition.Informatives.Steps;
using services.Modules.services.Exhbition.Commercials.Modification.Command.Edit.CommercialName;
using services.Modules.services.Exhbition.InformativeModification.Command.SaveDraft;
using services.Modules.services.Exhbition.Informatives.Modification.Command.Create;
using services.Modules.services.Exhbition.Informatives.Modification.Command.Edit.InformativeDate;
using services.Modules.services.Exhbition.Informatives.Modification.Command.Edit.InformativeModification;
using services.Modules.services.Exhbition.Informatives.Modification.Queries.GetByRequestNumber;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetDraft;

namespace api.Controllers.Modules.Services.Exhbition;

[Route("api/informative-modification")]
[ApiController]
public class InformativeModificationController
    : GenericController<InformativeModification, InformativeModificationCreateModel, BaseFilterParams>
{
    public InformativeModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] InformativeModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateInformativeModificationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] InformativeModificationCreateModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateInformativeModificationCommand(model);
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
            new GetInformativeModificationByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    //[HttpGet("{id:int}")]
    //public override async Task<IActionResult> Get(
    //    [FromRoute, Required] int id,
    //    CancellationToken cancellationToken = default
    //)
    //{
    //    var data = await _mediator.Send(new GetInformativeModificationByIdQuery(id), cancellationToken);
    //    return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    //}

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveInformativeMotdificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetInformativeModificationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    /// <summary>
    /// Update only the name of an informative modification
    /// </summary>
    [HttpPatch("{requestNumber}/name")]
    public async Task<IActionResult> UpdateName(
        string requestNumber,
        [FromBody] UpdateNameRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateInformativeNameCommand
        {
            RequestNumber = requestNumber,
            NameAr = request.NameAr,
            NameEn = request.NameEn,
        };

        await _mediator.Send(command, cancellationToken);

        return Ok(new { message = "Name updated successfully" });
    }

    [HttpPatch("{requestNumber}/date")]
    public async Task<IActionResult> UpdateDate(
        string requestNumber,
        [FromBody] InformativeDateModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateInformativeDateCommand { RequestNumber = requestNumber, InformativeDate = request };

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
            new GetInformativeModificationDetailsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
