using System.Net;
using core.Entities.Accounts.ProfessionalScientificHealthAssociations;
using core.Models.Accounts.ProfessionalScientificHealthAssociations.WriteModels;
using services.Modules.Accounts.ProfessionalScientificHealthAssociations.Commands.Create;
using services.Modules.Accounts.ProfessionalScientificHealthAssociations.Commands.Update;
using services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByLinkedAccountId;
using services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.GetByRequestNumber;
using services.Modules.Accounts.ProfessionalScientificHealthAssociations.Queries.PaginateProfessionalScientificHealthAssociations;

namespace api.Controllers.Modules.Accounts;

[ApiController]
[Route("api/professional-scientific-health-association")]
public sealed class ProfessionalScientificHealthAssociationController
    : GenericController<
        ProfessionalScientificHealthAssociation,
        WriteProfessionalScientificHealthAssociationDataModel,
        BaseFilterParams
    >
{
    public ProfessionalScientificHealthAssociationController(IMediator mediator)
        : base(mediator) { }

    [Authorize]
    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] WriteProfessionalScientificHealthAssociationDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new RegisterProfessionalScientificHealthAssociationCommand(model),
            cancellationToken
        );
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
            new ListProfessionalScientificHealthAssociationsQuery(pagingAndSortingParams, model),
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
            new GetProfessionalScientificHealthAssociationByLinkedAccountIdQuery(linkedAccountId),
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
            new GetProfessionalScientificHealthAssociationByRequestNumberQuery(requestNumber),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }

    [Authorize]
    [HttpPut("{linkedAccountId:int}")]
    public async Task<IActionResult> UpdateAsync(
        int linkedAccountId,
        [FromBody, Required] WriteProfessionalScientificHealthAssociationDataModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new UpdateProfessionalScientificHealthAssociationCommand(linkedAccountId, model),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
