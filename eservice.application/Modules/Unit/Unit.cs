using Infrastructure.Persistence.Data;
using services.Modules.Admin.Login;

namespace eservice.infrastructure.Unit;

public class Unit : IUnit
{
    public ILoginUserProfileService _loginUserProfileService { get; set; }

    public Unit(ApplicationDBContext context) { }
}
