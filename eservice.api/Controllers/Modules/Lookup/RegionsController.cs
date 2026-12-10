namespace WebApi.Controllers.Admin.Lookup;

[Route("api/regions")]
[ApiController]
public class RegionsController(IRegionService service)
    : GenericBaseController<Region, RegionModel, IRegionService, RegionFilterParams>(service)
{
    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Post([FromBody] RegionModel dto)
    {
        return await base.Post(dto);
    }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Put([FromBody] RegionModel dto)
    {
        return await base.Put(dto);
    }
}
