using System.Net;
using core.Entities.Accounts.CapabilitiesHeadquarters;
using core.FilterParamsModels.Accounts.CapabilitiesHeadquarters;
using core.Models.Accounts.CapabilitiesHeadquarters.WriteModels;
using services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Create;
using services.Modules.Accounts.CapabilitiesHeadquarters.Commands.Update;
using services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByLinkedAccountId;
using services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetByRequestNumber;
using services.Modules.Accounts.CapabilitiesHeadquarters.Queries.GetProfileById;
using services.Modules.Accounts.CapabilitiesHeadquarters.Queries.PaginateCapabilitiesHeadquarters;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/capabilities-headquarters")]
public sealed class CapabilitiesHeadquarterController
    : GenericController<
        CapabilitiesHeadquarter,
        WriteCapabilitiesHeadquarterDataModel,
        CapabilitiesHeadquarterFilterParams
    >
{
    public CapabilitiesHeadquarterController(IMediator mediator)
        : base(mediator) { }

    [Authorize]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteCapabilitiesHeadquarterDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new RegisterCapabilitiesHeadquarterCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [AllowAnonymous]
    [HttpGet("list")]
    public async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromQuery] CapabilitiesHeadquarterFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new ListCapabilitiesHeadquartersQuery(pagingAndSortingParams, model),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [AllowAnonymous]
    [HttpGet("GetByLinkedAccountId/{linkedAccountId:int}")]
    public async Task<IActionResult> GetByLinkedAccountId(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetCapabilitiesHeadquarterByLinkedAccountIdQuery(linkedAccountId),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [AllowAnonymous]
    [HttpGet("GetByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetCapabilitiesHeadquarterByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }


    [HttpGet("GetLocationDataById/{id:int}")]
    public async Task<IActionResult> GetLocationDataById(int id, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetCapabilitiesHeadquarterProfileByIdQuery(id), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        int linkedAccountId,
        [FromBody, Required] WriteCapabilitiesHeadquarterDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new UpdateCapabilitiesHeadquarterCommand(linkedAccountId, model),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
