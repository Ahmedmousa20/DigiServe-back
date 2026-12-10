using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Workshops;
using core.Models.services;
using core.Models.Services.Meetings;
using core.Models.Services.Meetings.New.WriteModels.Internal;
using core.Models.services.Meetings.Workshops.New.WriteModels;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Meetings.Workshops.New.Commands.Create;
using services.Modules.services.Meetings.Workshops.New.Commands.Migrate;
using services.Modules.services.Meetings.Workshops.New.Commands.RestartWorkflow;
using services.Modules.services.Meetings.Workshops.New.Commands.SaveDraft;
using services.Modules.services.Meetings.Workshops.New.Commands.Update;
using services.Modules.services.Meetings.Workshops.New.Commands.UpdateInternal;
using services.Modules.services.Meetings.Workshops.New.Queries.GetById;
using services.Modules.services.Meetings.Workshops.New.Queries.GetByRequestNumber;
using services.Modules.services.Meetings.Workshops.New.Queries.GetDraft;
using services.Modules.services.Meetings.Workshops.New.Queries.GetToComplete;

namespace api.Controllers.Modules.Services.Meetings.WorkshopControllers;

[Route("api/[controller]")]
[ApiController]
public class WorkshopsController
    : GenericController<Workshop, CreateWorkshopModel, BaseFilterParams>
{
    public WorkshopsController(IMediator mediator)
        : base(mediator) { }

    [Authorize()]
    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateWorkshopModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateWorkshopCommand(model);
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
        var command = new SaveWorkshopAsDraftCommand(model);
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
        var data = await _mediator.Send(new GetWorkshopByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [AllowAnonymous]
    [JsonIgnoreDefaults]
    [HttpPost("getPaged")]
    public override async Task<IActionResult> GetPagedAsync(
        [FromBody] PagedRequest pagedRequest,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PagedResult<Workshop>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<Workshop, Workshop>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    [Authorize]
    [HttpPut()]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateWorkshopModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateWorkshopCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpGet("complete/{requestNumber:required}")]
    public async Task<IActionResult> UpdateAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetWorkshopToCompleteDataQuery(requestNumber),
            cancellationToken
        );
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
        var result = await _mediator.Send(
            new GetWorkshopByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("updateInternal")]
    public async Task<IActionResult> UpdateInternalAsync(
        [FromBody, Required] UpdateInternalWorkshopModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new UpdateWorkshopInternalCommend(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetWorkshopDraftQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("restart-workflow/{requestNumber}"), AllowAnonymous]
    public async Task<IActionResult> RestartWorkFlowAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new RestartWorkshopWorkflowCommand(requestNumber), cancellationToken);
        return Ok();
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateWorkshop(
        [FromBody, Required] MigrateMettingModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateWorkshopCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
