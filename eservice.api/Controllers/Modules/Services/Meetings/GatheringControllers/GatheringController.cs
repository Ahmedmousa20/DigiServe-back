using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Gatherings.New;
using core.Models.services;
using core.Models.Services.Meetings;
using core.Models.Services.Meetings.Gatherings.New.ReadModels;
using core.Models.Services.Meetings.Gatherings.New.WriteModels;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Meetings.Gatherings.New.Commands.Create;
using services.Modules.services.Meetings.Gatherings.New.Commands.Migrate;
using services.Modules.services.Meetings.Gatherings.New.Commands.ReStartWorkflow;
using services.Modules.services.Meetings.Gatherings.New.Commands.SaveDraft;
using services.Modules.services.Meetings.Gatherings.New.Commands.Update;
using services.Modules.services.Meetings.Gatherings.New.Queries.GetById;
using services.Modules.services.Meetings.Gatherings.New.Queries.GetByRequestNumber;
using services.Modules.services.Meetings.Gatherings.New.Queries.GetDraft;
using services.Modules.services.Meetings.Gatherings.New.Queries.GetToComplete;

namespace api.Controllers.Modules.Services.Meetings.GatheringControllers;

[Route("api/[controller]")]
[ApiController]
public class GatheringController(IMediator mediator)
    : GenericController<Gathering, CreateGatheringModel, BaseFilterParams>(mediator)
{
    [RoleForType]
    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateGatheringModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateGatheringCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut()]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateGatheringModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateGatheringCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [RoleForType]
    [HttpPost("draft")]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveGatheringAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [RoleForType]
    [HttpGet("{id:int}")]
    public override async Task<IActionResult> Get(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetGatheringByIdQuery(id), cancellationToken);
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
            ApiResponse<PagedResult<Gathering>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<Gathering, Gathering>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    [RoleForType]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateAsync(
        [FromBody, Required] UpdateGatheringModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new UpdateGatheringInternalCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [Authorize]
    [RoleForType]
    [HttpGet("complete/{requestNumber:required}")]
    public async Task<IActionResult> GetCompleteDataAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetGatheringToCompleteDataQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    //[Authorize]
    //[RoleForType]
    [HttpGet("preview/{requestNumber:required}")]
    public async Task<IActionResult> PreviewForApplicantAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        GatheringReadModel result = await _mediator.Send(
            new GetGatheringByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("updateInternal")]
    public async Task<IActionResult> UpdateInternalAsync(
        [FromBody, Required] UpdateGatheringModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new UpdateGatheringInternalCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetGatheringDraftQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("restart-workflow/{requestNumber}"), AllowAnonymous]
    public async Task<IActionResult> RestartWorkFlowAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        await mediator.Send(new RestartGatheringWorkflowCommand(requestNumber), cancellationToken);
        return Ok();
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateWorkshop(
        [FromBody, Required] MigrateMettingModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateGatheringCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
