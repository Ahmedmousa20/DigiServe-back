using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Lecture.Modification;
using core.Models.services;
using core.Models.Services.Meetings.Lectures.Modification.WriteModels;
using core.Models.Services.Meetings.Lectures.New.WriteModels.Internal;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Exhbition.Informatives.New.Queries.GetDraft;
using services.Modules.services.Meetings.Lectures.Modification.Commands.SaveDraft;
using services.Modules.services.Meetings.Lectures.Modification.Commands.Update;
using services.Modules.services.Meetings.Lectures.Modification.Queries.GetLectureModificationSummary;
using services.Modules.services.Meetings.Lectures.Modification.Queries.GetToComplete;
using services.Modules.services.Meetings.Lectures.Modification.Queries.GetUpdateEmployeeModification;
using services.Modules.services.Meetings.Lectures.New.Commands.Create;
using services.Modules.services.Meetings.Lectures.New.Commands.UpdateInternal;

namespace api.Controllers.Modules.Services.Meetings.LectureController;

[RoleForType]
[ApiController]
[Route("api/lecture-modification")]
public class LecturesModificationController
    : GenericController<LectureModification, CreateLectureModificationModel, BaseFilterParams>
{
    public LecturesModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] CreateLectureModificationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateLectureModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveLectureModificationAsDraftCommand(model);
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
    /// Update an existing Lecture modification request.
    /// </summary>
    /// <param name="model">The updated Lecture modification model.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    [HttpPut("update")]
    public async Task<IActionResult> UpdateLectureModificationAsync(
        [FromBody] UpdateLectureModificationModel model,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateLectureModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("internal")]
    public async Task<IActionResult> UpdateLectureModificationAsync(
        [FromQuery] int id,
        [FromBody] UpdateLectureModificationRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateLectureModificationRequestCommand(id, request);
        await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    /// <summary>
    /// Gets a summary of the specified Lecture modification request.
    /// </summary>
    /// <param name="id">
    /// The unique identifier of the Lecture modification whose summary should be retrieved.
    /// </param>
    /// <param name="cancellationToken">
    /// A token to observe while waiting for the operation to complete.
    /// </param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing a standard API response with the Lecture
    /// modification summary data if found, or an appropriate error status.
    /// </returns>
    [HttpGet("summary/{requestNumber}")]
    public async Task<IActionResult> GetLectureModificationSummary(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetLectureModificationSummaryQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    /// <summary>
    /// Gets Lecture data for the employee modification form.
    /// </summary>
    /// <param name="id">The Lecture ID to retrieve data for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Lecture modification read model data.</returns>
    [HttpGet("Lecture/{id:int}/employee-modification")]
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
            ApiResponse<PagedResult<LectureModification>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<LectureModification, LectureModification>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    [HttpPut("updateInternal")]
    public async Task<IActionResult> UpdateInternalAsync(
        [FromBody, Required] UpdateInternalLectureModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new UpdateLectureModificationInternalCommend(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [HttpGet("complete/{requestNumber}")]
    public async Task<IActionResult> GetLectureModificationToCompleteDataAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetLectureModificationToCompleteDataQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
