using services.Modules.Lookup.SubLookup.Query;

namespace api.Controllers.Modules.Lookup;

[Route("api/sub-lookup"), AllowAnonymous]
[ApiController]
public class SubLookupController : GenericController<SubLookup, SubLookupModel, SublookupFilterParams>
{
    public SubLookupController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("SubLookupByLookupId")]
    [AllowAnonymous]
    public async Task<IActionResult> SubLookupByLookupId(int lookupId, CancellationToken cancellationToken = default) =>
        Ok(
            ApiResponse<IEnumerable<SubLookupModel>>.Success(
                await _mediator.Send(new SubLookupByLookupIdQuery(lookupId), cancellationToken)
            )
        );

    [HttpGet("GetActiveSubLookupByLookupTypeId")]
    [AllowAnonymous]
    public async Task<IActionResult> GetActiveSubLookupByLookupTypeId(
        int lookupTypeId,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<IEnumerable<SubLookupModel>>.Success(
                await _mediator.Send(new ActiveSubLookupByLookupTypeIdQuery(lookupTypeId), cancellationToken)
            )
        );
}
