using System.Net;
using core.Entities.Services.Meetings.Workshops.Modification;
using core.Models.services;
using core.Models.Services.Meetings.Workshops.Modification.WriteModels;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetDraft;
using services.Modules.services.Meetings.Workshops.Modification.Commands.Create;
using services.Modules.services.Meetings.Workshops.Modification.Commands.SaveDraft;
using services.Modules.services.Meetings.Workshops.Modification.Commands.Update;
using services.Modules.services.Meetings.Workshops.Modification.Queries.GetToComplete;
using services.Modules.services.Meetings.Workshops.Modification.Queries.GetUpdateEmployeeModification;
using services.Modules.services.Meetings.Workshops.Modification.Queries.GetWorkshopModificationSummary;

namespace api.Controllers.Modules.Services.Meetings.WorkshopControllers;

[ApiController]
[Route("api/workshop-modification")]
public class WorkshopsModificationController
    : GenericController<WorkshopModification, CreateWorkshopModificationModel, BaseFilterParams>
{
    public WorkshopsModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] CreateWorkshopModificationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateWorkshopModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveWorkshopModificationAsDraftCommand(model);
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
    /// Update an existing workshop modification request.
    /// </summary>
    /// <param name="model">The updated workshop modification model.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    [HttpPut("update")]
    public async Task<IActionResult> UpdateWorkshopModificationAsync(
        [FromBody] UpdateWorkshopModificationModel model,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateWorkshopModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("internal")]
    public async Task<IActionResult> UpdateWorkshopModificationAsync(
        [FromQuery] int id,
        [FromBody] UpdateWorkshopModificationRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateWorkshopModificationRequestCommand(id, request);
        await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    /// <summary>
    /// Gets a summary of the specified workshop modification request.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the workshop modification whose summary should be retrieved.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to observe while waiting for the operation to complete.
    /// </param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing a standard API response with the workshop
    /// modification summary data if found, or an appropriate error status.
    /// </returns>
    [HttpGet("summary/{requestNumber}")]
    public async Task<IActionResult> GetWorkshopModificationSummary(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetWorkshopModificationSummaryQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    /// <summary>
    /// Gets workshop data for the employee modification form.
    /// </summary>
    /// <param name="id">The workshop ID to retrieve data for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Workshop modification read model data.</returns>
    [HttpGet("workshop/{id:int}/employee-modification")]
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
            ApiResponse<PagedResult<WorkshopModification>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<WorkshopModification, WorkshopModification>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    [HttpGet("complete/{requestNumber}")]
    public async Task<IActionResult> GetWorkshopModificationToCompleteDataAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetWorkshopModificationToCompleteDataQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
