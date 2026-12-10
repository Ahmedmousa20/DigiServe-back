using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Lecture.New;
using core.Models.services;
using core.Models.services.Meetings.Lectures.New.WriteModels;
using core.Models.Services.Meetings.Lectures.New.WriteModels;
using core.Models.Services.Meetings.Lectures.New.WriteModels.Internal;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Meetings.Lectures.New.Commands.Create;
using services.Modules.services.Meetings.Lectures.New.Commands.Migrate;
using services.Modules.services.Meetings.Lectures.New.Commands.SaveDraft;
using services.Modules.services.Meetings.Lectures.New.Commands.Update;
using services.Modules.services.Meetings.Lectures.New.Commands.UpdateInternal;
using services.Modules.services.Meetings.Lectures.New.Queries.GetById;
using services.Modules.services.Meetings.Lectures.New.Queries.GetByRequestNumber;
using services.Modules.services.Meetings.Lectures.New.Queries.GetDraft;
using services.Modules.services.Meetings.Lectures.New.Queries.GetToComplete;

namespace api.Controllers.Modules.Services.Meetings.LectureController;

//[RoleForType]
[Route("api/[controller]")]
[ApiController]
public class LecturesController : GenericController<Lecture, CreateLectureModel, BaseFilterParams>
{
    public LecturesController(IMediator mediator)
        : base(mediator) { }

    [Authorize()]
    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateLectureModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateLectureCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveLectureAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public override async Task<IActionResult> Get(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetLectureByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [JsonIgnoreDefaults]
    [HttpPost("getPaged")]
    public override async Task<IActionResult> GetPagedAsync(
        [FromBody] PagedRequest pagedRequest,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PagedResult<Lecture>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<Lecture, Lecture>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    [HttpPut(), RoleForType]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateLectureModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateLectureCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    //[HttpPut("update"), RoleForType]
    //public async Task<IActionResult> PutAsync(
    //    [FromBody, Required] UpdateLectureModel model,
    //    CancellationToken cancellationToken = default
    //)
    //{
    //    var result = await _mediator.Send(new UpdateLectureCommand(model), cancellationToken);
    //    return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    //}

    [Authorize]
    [HttpGet("complete/{requestNumber:required}")]
    public async Task<IActionResult> UpdateAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetLectureToCompleteDataQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [RoleForType]
    [HttpGet("preview/{requestNumber:required}")]
    public async Task<IActionResult> PreviewForApplicantAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetLectureByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("updateInternal")]
    public async Task<IActionResult> UpdateInternalAsync(
        [FromBody, Required] UpdateInternalLectureModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new UpdateLectureInternalCommend(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetLectureDraftQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateLecture(
        [FromBody, Required] MigrateLectureModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateLectureCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
