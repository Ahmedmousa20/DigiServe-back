namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/nationalities")]
public class NationalityController(INationalityService service)
    : GenericBaseController<Nationality, NationalityModel, INationalityService, LookupFilterParams>(service)
{
    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Post([FromBody] NationalityModel dto)
    {
        return await base.Post(dto);
    }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> Put([FromBody] NationalityModel dto)
    {
        return await base.Put(dto);
    }
}
