using services.Modules.Lookup.LookUp.Query.GetActiveLookupByLookupTypeId;

namespace api.Controllers.Modules.Lookup;

[Route("api/lookup"), AllowAnonymous]
[ApiController]
public class LookupController : GenericController<LookUp, LookupModel, LookupFilterParams>
{
    public LookupController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("GetLookupByLookupTypeId")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLookupByLookupTypeId(
        int LookupTypeId,
        CancellationToken cancellationToken = default
    )
    {
        IEnumerable<LookupModel> result = await _mediator.Send(
            new GetLookupByLookupTypeIdQuery(LookupTypeId),
            cancellationToken
        );
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    [HttpGet("GetActiveLookupByLookupTypeId")]
    [AllowAnonymous]
    public async Task<IActionResult> GetActiveLookupByLookupTypeId(
        int LookupTypeId,
        CancellationToken cancellationToken = default
    )
    {
        IEnumerable<LookupModel> result = await _mediator.Send(
            new GetActiveLookupByLookupTypeIdQuery(LookupTypeId),
            cancellationToken
        );
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    [HttpGet("active")]
    [AllowAnonymous]
    public override async Task<ActionResult<ApiResponse>> GetActiveAsync(
        bool? isActive = true,
        CancellationToken cancellationToken = default
    ) => await base.GetActiveAsync(isActive, cancellationToken);
}
