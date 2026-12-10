using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Internships.Modification;
using core.Models.services;
using core.Models.Services.Meetings.Internships.Modification.WriteModels;
using core.Models.Services.Meetings.New.WriteModels.Internal;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Meetings.Internships.Modification.Commands.Create;
using services.Modules.services.Meetings.Internships.Modification.Commands.SaveDraft;
using services.Modules.services.Meetings.Internships.Modification.Commands.Update;
using services.Modules.services.Meetings.Internships.Modification.Queries.GetInternshipModificationSummary;
using services.Modules.services.Meetings.Internships.Modification.Queries.GetToComplete;
using services.Modules.services.Meetings.Internships.Modification.Queries.GetUpdateEmployeeModification;

namespace api.Controllers.Modules.Services.Meetings.Internships;

[ApiController]
[Route("api/internship-modification")]
public class InternshipsModificationController
    : GenericController<InternshipModification, CreateInternshipModificationModel, BaseFilterParams>
{
    public InternshipsModificationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost, RoleForType]
    public override async Task<IActionResult> PostAsync(
        [FromBody] CreateInternshipModificationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateInternshipModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("draft"), RoleForType]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveInternshipModificationAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    //[HttpGet("draft/{requestNumber}")]
    //public override async Task<IActionResult> GetDraft(
    //    [FromRoute] string requestNumber,
    //    CancellationToken cancellationToken = default
    //)
    //{
    //    var data = await _mediator.Send(new GetInternshipModificationDraftQuery(requestNumber), cancellationToken);

    //    return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    //}

    /// <summary>
    /// Update an existing workshop modification request.
    /// </summary>
    /// <param name="model">The updated workshop modification model.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    [HttpPut("update"), RoleForType]
    public async Task<IActionResult> UpdateInternshipModificationAsync(
        [FromBody] UpdateInternshipModificationModel model,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateInternshipModificationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("internal"), RoleForType]
    public async Task<IActionResult> UpdateInternshipInternalModificationAsync(
        [FromBody] UpdateInternalMeetingRequestModel request,
        CancellationToken cancellationToken
    )
    {
        var command = new UpdateInternshipModificationRequestCommand(request);
        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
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
    [HttpGet("summary/{requestNumber}"), RoleForType]
    public async Task<IActionResult> GetInternshipModificationSummary(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetInternshipModificationSummaryQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    /// <summary>
    /// Gets workshop data for the employee modification form.
    /// </summary>
    /// <param name="id">The workshop ID to retrieve data for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Workshop modification read model data.</returns>
    [HttpGet("workshop/{id:int}/employee-modification"), RoleForType]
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
            ApiResponse<PagedResult<InternshipModification>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<InternshipModification, InternshipModification>(
                        pagedRequest,
                        typeof(GetPagedConfig)
                    ),
                    cancellationToken
                )
            )
        );

    [HttpGet("complete/{requestNumber}")]
    public async Task<IActionResult> GetInternshipModificationToCompleteDataAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetInternshipModificationToCompleteDataQuery(requestNumber),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }
}
