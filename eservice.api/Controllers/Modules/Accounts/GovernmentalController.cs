using api.Filters;
using core.Entities.Accounts.Governmentals;
using core.Models.Accounts.Governmentals;
using services.Modules.Accounts.Governmentals.Commands.Register;
using services.Modules.Accounts.Governmentals.Commands.Update;
using services.Modules.Accounts.Governmentals.Queries.GetByLinkedAccountId;
using services.Modules.Accounts.Governmentals.Queries.GetByRequestNumber;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/governmental")]
public sealed class GovernmentalController : GenericController<Governmental, WriteGovernmentalModel, BaseFilterParams>
{
    public GovernmentalController(IMediator mediator)
        : base(mediator) { }

    [RoleForType]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteGovernmentalModel model,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(await _mediator.Send(new RegisterGovernmentalCommand(model), cancellationToken));
    }

    [HttpGet("preview/{linkedAccountId}")]
    public async Task<IActionResult> GetByLinkedAccountIdAsync(
        [FromRoute] int linkedAccountId,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new GetGovernmentalByLinkedAccountIdQuery(linkedAccountId)));

    [HttpGet("GetByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumberAsync(
        [FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new GetGovernmentalByRequestNumberQuery(requestNumber), cancellationToken));

    [RoleForType]
    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute] int linkedAccountId,
        [FromBody, Required] WriteGovernmentalModel model,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new UpdateGovernmentalCommand(linkedAccountId, model), cancellationToken));
}
