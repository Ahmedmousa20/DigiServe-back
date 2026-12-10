using System.Net;
using api.Filters;
using core.Entities.Services.CancellationRequest;
using core.Models.services;
using core.Models.Services.Cancellation.WriteModels;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Cancellation.Commend.Create;
using services.Modules.services.Cancellation.Commend.SaveDraft;
using services.Modules.services.Cancellation.Commend.Update;
using services.Modules.services.Cancellation.Queries.GetEmployeeCancelRequest;
using services.Modules.services.Cancellation.Queries.GetSaveDraft;

namespace api.Controllers.Modules.Services;

[ApiController]
[Route("api/cancellation")]
public class CancellationController : GenericController<CancellationRequest, CreateCancellationModel, BaseFilterParams>
{
    public CancellationController(IMediator mediator)
        : base(mediator) { }

    [RoleForType]
    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] CreateCancellationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateCancellationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [AllowAnonymous]
    [JsonIgnoreDefaults]
    [HttpPost("getPaged")]
    public override async Task<IActionResult> GetPagedAsync(
        [FromBody] PagedRequest pagedRequest,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PagedResult<CancellationRequest>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<CancellationRequest, CancellationRequest>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    [RoleForType]
    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveCancellationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [RoleForType]
    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetCancellationDraftQuery(requestNumber), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [RoleForType]
    [HttpGet("employee/{serviceId}/{requestNumber}")]
    public async Task<IActionResult> GetEmployeeCancellationRequest(
        [FromRoute] int serviceId,
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetEmployeeCancellationRequestQuery(RequestNumber: requestNumber, ServiceId: serviceId),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [RoleForType]
    [HttpPut()]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateCancellationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateCancellationCommand(model), cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
