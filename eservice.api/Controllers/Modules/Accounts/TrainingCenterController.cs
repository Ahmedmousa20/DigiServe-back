using System.Net;
using api.Filters;
using core.Entities.Accounts.TrainingCenters;
using core.Models.Accounts.TrainingCenters.WriteModels;
using services.Modules.Accounts.TrainingCenters.Commands.Register;
using services.Modules.Accounts.TrainingCenters.Commands.Update;
using services.Modules.Accounts.TrainingCenters.Queries.GetByLinkedAccountId;
using services.Modules.Accounts.TrainingCenters.Queries.GetByRequestNumber;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/training-centers")]
public sealed class TrainingCenterController
    : GenericController<TrainingCenter, WriteTrainingCenterDataModel, BaseFilterParams>
{
    public TrainingCenterController(IMediator mediator)
        : base(mediator) { }

    [RoleForType]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteTrainingCenterDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new RegisterTrainingCenterCommand(model), cancellationToken);
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result ));
    }

    [RoleForType]
    [HttpGet("linked-account/{linkedAccountId:int}")]
    public async Task<IActionResult> GetByLinkedAccountId(
        int linkedAccountId,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(
            await _mediator.Send(new GetTrainingCenterByLinkedAccountIdQuery(linkedAccountId), cancellationToken)
        );
    }

    [RoleForType]
    [HttpGet("GetByRequestNumber/{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(await _mediator.Send(new GetTrainingCenterByRequestNumberQuery(requestNumber), cancellationToken));
    }

    [RoleForType]
    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        int linkedAccountId,
        [FromBody, Required] WriteTrainingCenterDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(
            await _mediator.Send(new UpdateTrainingCenterCommand(linkedAccountId, model), cancellationToken)
        );
    }
}
