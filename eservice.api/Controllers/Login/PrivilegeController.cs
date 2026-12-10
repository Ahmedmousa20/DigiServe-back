using core.FilterParamsModels.Login;

namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/privilege")]
public class PrivilegeController
    : GenericBaseController<Privilege, PrivilegeModel, IPrivilegeService, PrivilegeFilterParams>
{
    public PrivilegeController(IPrivilegeService service)
        : base(service) { }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> Post([FromBody] PrivilegeModel dto)
    {
        return await base.Post(dto);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> Put([FromBody] PrivilegeModel dto)
    {
        return await base.Put(dto);
    }
}
