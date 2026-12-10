namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/subscribe")]
public class SubscribeController
    : GenericBaseController<Subscribe, SubscribeModel, ISubscribeService, SubscribeFilterParams>
{
    public SubscribeController(ISubscribeService service)
        : base(service) { }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> Post([FromBody] SubscribeModel dto)
    {
        return await base.Post(dto);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> Put([FromBody] SubscribeModel dto)
    {
        return await base.Put(dto);
    }
}
