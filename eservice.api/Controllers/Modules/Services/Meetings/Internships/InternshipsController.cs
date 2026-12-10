using System.Net;
using api.Filters;
using core.Entities.Services.Meetings.Internships.New;
using core.Models.services;
using core.Models.services.Meetings.Internships.New.WriteModels;
//using core.Models.Services.Meetings.Internships.New.ReadModels;
using core.Models.Services.Meetings.Internships.New.WriteModels;
using core.Models.Services.Meetings.New.WriteModels.Internal;
using core.Models.SharedModels.Requests.GetPagedRequest.Policy.Config;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using services.Generic.CQRS.Queries.GetPaged;
using services.Modules.services.Meetings.Internships.New.Commands.Create;
using services.Modules.services.Meetings.Internships.New.Commands.Migrate;
using services.Modules.services.Meetings.Internships.New.Commands.SaveDraft;
using services.Modules.services.Meetings.Internships.New.Commands.Update;
using services.Modules.services.Meetings.Internships.New.Commands.UpdateInternal;
using services.Modules.services.Meetings.Internships.New.Queries.GetById;
using services.Modules.services.Meetings.Internships.New.Queries.GetByRequestNumber;
using services.Modules.services.Meetings.Internships.New.Queries.GetDraft;
using services.Modules.services.Meetings.Internships.New.Queries.GetToComplete;

namespace api.Controllers.Modules.Services.Meetings.Internships;

[Route("api/internships")]
[ApiController]
public class InternshipsController : GenericController<Internship, CreateInternshipModel, BaseFilterParams>
{
    public InternshipsController(IMediator mediator)
        : base(mediator) { }

    [HttpPost(), RoleForType]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] CreateInternshipModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateInternshipCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("draft"), RoleForType]
    public async Task<IActionResult> SaveAsDraftAsync(
        [FromBody, Required] SaveDraftModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new SaveInternshipAsDraftCommand(model);
        await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpGet("{id:int}"), RoleForType]
    public override async Task<IActionResult> Get(
        [FromRoute, Required] int id,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(new GetInternshipByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpPut(), RoleForType]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateInternshipModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateInternshipCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    //[AllowAnonymous]
    //[JsonIgnoreDefaults]
    //[HttpPost("getPaged")]
    //public override async Task<IActionResult> GetPagedAsync(
    //    [FromBody] PagedRequest pagedRequest,
    //    CancellationToken cancellationToken = default
    //) =>
    //    Ok(
    //        ApiResponse<PagedResult<Internship>>.Success(
    //            await _mediator.Send(
    //                new GetPagedQuery<Internship, InternshipReadModel>(pagedRequest, typeof(GetPagedConfig)),
    //                cancellationToken
    //            )
    //        )
    //    );

    [AllowAnonymous]
    [JsonIgnoreDefaults]
    [HttpPost("getPaged")]
    public override async Task<IActionResult> GetPagedAsync(
        [FromBody] PagedRequest pagedRequest,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PagedResult<Internship>>.Success(
                await _mediator.Send(
                    new GetPagedQuery<Internship, Internship>(pagedRequest, typeof(GetPagedConfig)),
                    cancellationToken
                )
            )
        );

    //[HttpPut(), RoleForType]
    //public override async Task<IActionResult> PutAsync(
    //    [FromBody, Required] CreateInternshipModel model,
    //    CancellationToken cancellationToken = default
    //)
    //{
    //    var result = await _mediator.Send(new UpdateInternshipCommand(model), cancellationToken);
    //    return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    //}

    [HttpGet("complete/{requestNumber:required}"), RoleForType]
    public async Task<IActionResult> UpdateAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetInternshipToCompleteDataQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("preview/{requestNumber:required}"), RoleForType]
    public async Task<IActionResult> PreviewForApplicantAsync(
        [Required, FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetInternshipByRequestNumberQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [HttpPut("internal"), RoleForType]
    public async Task<IActionResult> UpdateInternalAsync(
        [FromBody, Required] UpdateInternalMeetingRequestModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new UpdateInternshipInternalCommend(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK));
    }

    [HttpGet("draft/{requestNumber}")]
    public override async Task<IActionResult> GetDraft(
        [FromRoute, Required] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetInternshipDraftQuery(requestNumber), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("migrate")]
    [AllowAnonymous]
    public async Task<IActionResult> MigrateWorkshop(
        [FromBody, Required] MigrateInternshipModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new MigrateInternshipCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
