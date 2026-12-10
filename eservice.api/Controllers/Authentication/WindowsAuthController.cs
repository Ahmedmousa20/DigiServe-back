using Core.Models.Auth.Login;
using infra.Repository.Modules.Authentication.User;
using services.Modules.Authentication.Commands.LoginInternal;

[ApiController]
[Route("api/windows-auth")]
public class WindowsAuthController(IMediator mediator) : ControllerBase
{
    readonly IMediator _mediator = mediator;

    private readonly IUserRepository _users;

    //[Authorize(AuthenticationSchemes = NegotiateDefaults.AuthenticationScheme)]
    [Authorize(AuthenticationSchemes = "Windows")]
    [HttpGet("login")]
    public async Task<IActionResult> Login()
    {
        var identity = User.Identity;

        if (identity == null || !identity.IsAuthenticated)
            return Unauthorized("Not authenticated by domain");

        var fullName = identity.Name; // DOMAIN\ahmed
        var username = fullName.Split('\\').Last();
        //  var username = "emplic";
        LoginInternalModel model = new LoginInternalModel();
        model.UserName = username;
        var result = await _mediator.Send(new LoginInternalCommand(model));
        var apiResponse = ApiResponse<AuthModel>.Success(result);
        return Ok(apiResponse);
    }

    [Authorize(AuthenticationSchemes = "Windows")]
    [HttpPost("login-internal")]
    public async Task<IActionResult> LoginAsync([FromBody] LoginModel model)
    {
        var identity = User.Identity;

        if (identity == null || !identity.IsAuthenticated)
            return Unauthorized("Not authenticated by domain");

        var fullName = identity.Name; // DOMAIN\ahmed
        var username = fullName.Split('\\').Last();
        LoginInternalModel model2 = new LoginInternalModel();
        model2.UserName = model.UserName;
        var result = await _mediator.Send(new LoginInternalCommand(model2));
        var apiResponse = ApiResponse<AuthModel>.Success(result);
        return Ok(apiResponse);
    }
}
