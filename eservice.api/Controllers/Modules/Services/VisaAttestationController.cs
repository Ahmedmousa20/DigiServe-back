using System.Net;
using api.Filters;
using core.Entities.Services.VisaAttestationsRequests;
using core.FilterParamsModels.Services.VisaAttestation;
using core.Models.Services.VisaAttestation.WriteModels;
using services.Modules.services.VisaAttestation.Command.Create;
using services.Modules.services.VisaAttestation.Command.Update;
using services.Modules.services.VisaAttestation.Queries.GetByRequestNumber;
using services.Modules.services.VisaAttestation.Queries.GetWithPaging;

namespace api.Controllers.Modules.Services;

[Route("api/visa-attestation")]
[ApiController]
public class VisaAttestationController
    : GenericController<VisaAttestationRequest, CreateVisaAttestationModel, VisaAttestationFilterParams>
{
    public VisaAttestationController(IMediator mediator)
        : base(mediator) { }

    [HttpPost]
    public override async Task<IActionResult> PostAsync(
        [FromBody] CreateVisaAttestationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new CreateVisaAttestationCommand(model);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPut]
    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] CreateVisaAttestationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var command = new UpdateVisaAttestationCommand(model);

        var result = await _mediator.Send(command, cancellationToken);

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }


    [HttpPost("pagination")]
    [RoleForType]
    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] Core.FilterParamsModels.PagingAndSortingParams pagingAndSortingParams,
        [FromBody] VisaAttestationFilterParams model,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            new ApiResponse(
                status: (int)HttpStatusCode.OK,
                data: await _mediator.Send(
                    new GetVisaAttestationWithPagingQuery(pagingAndSortingParams, model),
                    cancellationToken
                )
            )
        );

    [HttpGet("{requestNumber}")]
    public async Task<IActionResult> GetByRequestNumber(
        string requestNumber,
        int fkServiceId,
        bool isCreate,
        CancellationToken cancellationToken = default
    )
    {
        var data = await _mediator.Send(
            new GetVisaAttestationByRequestNumberQuery(requestNumber, fkServiceId, isCreate),
            cancellationToken
        );
        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: data));
    }

    [HttpGet("details/{requestNumber}")]
    public async Task<IActionResult> GetDetails(
        string requestNumber,
        int fkServiceId,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetVisaAttestationDetailsByRequestNumberQuery(requestNumber, fkServiceId),
            cancellationToken
        );

        return Ok(new ApiResponse(status: (int)HttpStatusCode.OK, data: result));
    }
}
