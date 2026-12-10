using Microsoft.Extensions.Caching.Memory;
using services.Generic.CQRS.Queries.GetAll;
using services.Modules.Lookup.Country.Queries;

namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/countries")]
public class CountryController : GenericController<Country, CountryModel, LookupFilterParams>
{
    private readonly IMemoryCache _cache;

    public CountryController(IMediator mediator, IMemoryCache cache)
        : base(mediator)
    {
        _cache = cache;
    }

    [HttpGet("{id:int}/regions")]
    public async Task<IActionResult> GetCountryByIdIncludedRegion(
        [Required] [FromRoute] int id,
        CancellationToken cancellationToken = default
    )
    {
        return Ok(await _mediator.Send(new GetCountryByIdIncludedRegionQuery(id), cancellationToken));
    }

    [HttpGet, AllowAnonymous]
    public override async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var cacheKey = $"GetAll:{typeof(Country).FullName}:{typeof(CountryModel).FullName}";

        // 1) IF cached -> return4
        if (_cache.TryGetValue(cacheKey, out IReadOnlyList<CountryModel>? cached) && cached is not null)
        {
            return Ok(new ApiResponse((int)StatusCodeValue.Success, data: cached));
        }

        // 2) Not cached -> load from mediator
        var result = await _mediator.Send(new GetAllEntitiesQuery<Country, CountryModel>(), cancellationToken);

        // 3) Cache it
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
            SlidingExpiration = TimeSpan.FromMinutes(2),
        };

        _cache.Set(cacheKey, result, options);

        // 4) Return
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override Task<IActionResult> PostAsync(
        [FromBody, Required] CountryModel model,
        CancellationToken cancellationToken = default
    ) => base.PostAsync(model, cancellationToken);

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override Task<IActionResult> PutAsync(
        [FromBody, Required] CountryModel model,
        CancellationToken cancellationToken = default
    ) => base.PutAsync(model, cancellationToken);
}
