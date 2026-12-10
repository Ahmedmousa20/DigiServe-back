using services.Modules.Admin.Login;

namespace eservice.infrastructure.Unit;

public interface IUnit
{
    public ILoginUserProfileService _loginUserProfileService { get; set; }
}
