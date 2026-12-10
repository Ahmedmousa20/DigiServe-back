using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Gatherings.Modification;
using core.Models.services;
using core.Models.Services.Meetings.Gatherings.Modification.WriteModels;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetDraft;
using services.Modules.services.Meetings.Gatherings.Modification.Commands.Create;
using services.Modules.services.Meetings.Gatherings.Modification.Commands.SaveDraft;
using services.Modules.services.Meetings.Gatherings.Modification.Commands.Update;
using services.Modules.services.Meetings.Gatherings.Modification.Commands.Update.UpdateGatheringModificationRequest;
using services.Modules.services.Meetings.Gatherings.Modification.Queries.GetSummary;
using services.Modules.services.Meetings.Gatherings.Modification.Queries.GetToComplete;
using services.Modules.services.Meetings.Gatherings.Modification.Queries.GetUpdateEmployeeModification;

namespace api.Controllers.Modules.Services.Meetings.GatheringControllers;

[Route("api/gathering-modification")]
[ApiController]
public class GatheringModificationController
    : GenericController<GatheringModification, CreateGatheringModificationModel, BaseFilterParams>
{
    public GatheringModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    [RoleForType]
    public override async Task<IActionResult> PostAsync(
        [Required] [FromBody] CreateGatheringModificationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateGatheringModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveGatheringModificationAsDraftCommand(model);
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
    /// Update an existing gathering modification request.
    /// </summary>
    /// <param name="model">The updated gathering modification model.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    [HttpPut("update")]
    public async Task<IActionResult> UpdateGatheringModificationAsync(
        [FromBody] UpdateGatheringModificationModel model,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateGatheringModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("internal")]
    public async Task<IActionResult> UpdateGatheringModificationAsync(
        [FromQuery] int id,
        [FromBody] UpdateGatheringModificationRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateGatheringModificationRequestCommand(id, request);
        await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    /// <summary>
    /// Gets a summary of the specified gathering modification request.
    /// </summary>
    /// <param name="requestNumber">
    /// The request number of the gathering modification whose summary should be retrieved.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to observe while waiting for the operation to complete.
    /// </param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing a standard API response with the gathering
    /// modification summary data if found, or an appropriate error status.
    /// </returns>
    [HttpGet("summary/{requestNumber}")]
    public async Task<IActionResult> GetGatheringModificationSummary(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetGatheringModificationSummaryQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    /// <summary>
    /// Gets gathering data for the employee modification form.
    /// </summary>
    /// <param name="id">The gathering ID to retrieve data for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Gathering modification read model data.</returns>
    [HttpGet("gathering/{id:int}/employee-modification")]
    public async Task<IActionResult> GetUpdateEmployeeModificationAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetUpdateEmployeeModificationQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPost("getPaged")]
    public override async Task<IActionResult> GetPagedAsync(
        [FromBody] PagedRequest pagedRequest,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PagedResult<GatheringModification>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<GatheringModification, GatheringModification>(
                        pagedRequest,
                        typeof(GetPagedConfig)
                    ),
                    cancellationToken
                )
            )
        );

    [HttpGet("complete/{requestNumber}")]
    public async Task<IActionResult> GetGatheringModificationToCompleteDataAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetGatheringModificationToCompleteDataQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
