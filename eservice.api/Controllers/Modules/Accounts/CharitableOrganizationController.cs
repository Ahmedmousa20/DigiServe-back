using System.Net;
using core.Entities.Accounts.CharitableOrganizations;
using core.Models.Accounts.CharitableOrganizations.WriteModels;
using services.Modules.Accounts.CharitableOrganizations.Commands.Create;
using services.Modules.Accounts.CharitableOrganizations.Commands.Update;
using services.Modules.Accounts.CharitableOrganizations.Queries.GetByLinkedAccountId;
using services.Modules.Accounts.CharitableOrganizations.Queries.GetByRequestNumber;
using services.Modules.Accounts.CharitableOrganizations.Queries.List;

namespace api.Controllers.Modules.Accounts;

[Route("api/[controller]")]
[ApiController]
public class CharitableOrganizationController
    : GenericController<CharitableOrganization, WriteCharitableOrganizationsDataModel, BaseFilterParams>
{
    public CharitableOrganizationController(IMediator mediator)
        : base(mediator) { }

    [Authorize]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteCharitableOrganizationsDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new RegisterCharitableOrganizationsCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [AllowAnonymous]
    [HttpGet("list")]
    public async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromQuery] BaseFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new ListCharitableOrganizationsQuery(pagingAndSortingParams, model),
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
            new GetCharitableOrganizationsByLinkedAccountIdQuery(linkedAccountId),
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
            new GetCharitableOrganizationsByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        int linkedAccountId,
        [FromBody, Required] WriteCharitableOrganizationsDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new UpdateCharitableOrganizationsCommand(linkedAccountId, model),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
