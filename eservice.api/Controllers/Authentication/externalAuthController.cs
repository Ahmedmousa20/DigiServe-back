using System.Net;
using api.Extensions.ServiceCollection;
// using api.Extensions.ServiceCollection; // unused while rate limiting is disabled
using core.Models.Auth;
using Core.Models.Auth.Login;
using Core.Models.Auth.Register;
using core.Models.Login;
using Microsoft.AspNetCore.RateLimiting;
// using Microsoft.AspNetCore.RateLimiting; // unused while rate limiting is disabled
using services.Common.Commands.GenerateOtp;
using services.Common.Commands.SendPublicOtp;
using services.Common.Commands.VerifyOtp;
using services.Common.Commands.VerifyPublicOtp;
using Services.Error;
using services.Modules.Authentication.Commands.ChangeUserRoles;
using services.Modules.Authentication.Commands.ConfirmChangePassword;
using services.Modules.Authentication.Commands.Login;
using services.Modules.Authentication.Commands.LoginViaNafath;
using services.Modules.Authentication.Commands.Logout;
using services.Modules.Authentication.Commands.RefreshToken;
using services.Modules.Authentication.Commands.SendNafathCode;
using services.Modules.Authentication.Commands.UserActivation;
using services.Modules.Authentication.Queries.CheckRegisterAvailability;
using services.Modules.Authentication.Queries.GetCurrentUserData;

namespace Controllers.Authentication;

[AllowAnonymous]
[Route("api/externalAuth")]
[ApiController]
public class externalAuthController(IMediator mediator) : ControllerBase
{
    readonly IMediator _mediator = mediator;

    [HttpPost("login")]
    [EnableRateLimiting(RateLimitExtensions.SecurityRateLimitPolicyName)]
    public async Task<IActionResult> LoginAsync([FromBody] LoginModel model)
    {
        var result = await _mediator.Send(new LoginCommand(model));
        var apiResponse = ApiResponse<AuthModel>.Success(result);
        return Ok(apiResponse);
    }

    [HttpPost("nafath/code/{nationalId}"), AllowAnonymous]
    public async Task<IActionResult> LoginViaNafathAsync(
        [FromRoute] string nationalId,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new SendNafathCodeCommand(nationalId), cancellationToken));

    [HttpPost("nafath/auth"), AllowAnonymous]
    public async Task<ActionResult<AuthModel>> LoginViaNafathAsync(
        [FromBody] LoginViaNafathModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await mediator.Send(new LoginViaNafathCommand(model), cancellationToken);
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterModel model)
    {
        var result = await _mediator.Send(new RegisterCommand(model));
        var apiResponse = ApiResponse<AuthModel>.Success(result);
        return Ok(apiResponse);
    }

    // Called while the user types in the registration form, hence its own (looser) rate limit.
    [HttpPost("register/availability")]
    [EnableRateLimiting(RateLimitExtensions.AvailabilityRateLimitPolicyName)]
    public async Task<IActionResult> CheckRegisterAvailabilityAsync(
        [FromBody] RegisterAvailabilityModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new CheckRegisterAvailabilityQuery(model), cancellationToken);
        var apiResponse = ApiResponse<RegisterAvailabilityResult>.Success(result);
        return Ok(apiResponse);
    }

    [HttpGet("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken(CancellationToken cancellationToken = default)
    {
        var refreshResult = await _mediator.Send(new RefreshTokenCommand(), cancellationToken);
        if (refreshResult.Success)
        {
            var result = ApiResponse<string>.Success("Token refreshed successfully");
            return Ok(result);
        }
        else
        {
            throw new UnauthorizedAccessException(ErrorMessages.ForbiddenAccess);
        }
    }

    // The user-data cookie is HttpOnly, so the SPA reads the signed-in user from here.
    // Anonymous on purpose: returns null data instead of 401 when nobody is signed in.
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetCurrentUserDataQuery(), cancellationToken);
        return Ok(ApiResponse<UserDataModel?>.Success(result));
    }

    [HttpGet("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken = default)
    {
        await _mediator.Send(new LogoutCommand(), cancellationToken);
        return Ok();
    }

    [HttpPost("otp")]
    [AllowAnonymous]
    public async Task<IActionResult> SendOTPAsync(
        [FromBody] OtpSendRequest model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new GenerateOtpCommand(model));
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpPut("otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOTPAsync(
        [FromBody] OtpVerifyRequest model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new VerifyOtpCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpPost("public/otp")]
    [AllowAnonymous]
    public async Task<IActionResult> SendOTPAsync(
        [FromBody] SendPublicOtpModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new SendPublicOtpCommand(model));
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpPut("public/otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOTPAsync(
        [FromBody] VerifyPublicOtpModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new VerifyPublicOtpCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK));
    }

    [HttpPost("password/reset")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmChangePasswordOtpAsync(
        [FromBody] ResetPasswordModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new ConfirmChangePasswordCommand(model));
        return Ok(result);
    }

    [HttpPost("password/resetOther")]
    public async Task<IActionResult> ResetOtherPasswordAsync(
        [FromBody] ResetOtherPassword model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new ChangeOtherPasswordCommand(model));
        return Ok(result);
    }

    [HttpPut("activation")]
    [AllowAnonymous]
    public async Task<IActionResult> ChangeUserActivationAsync(
        [FromBody] UserActivationModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UserActivationCommand(model));
        return Ok(result);
    }

    [HttpPut("users/roles")]
    public async Task<IActionResult> ChangeUserRolesAsync(
        [FromBody] ChangeUserRolesModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new ChangeUserRolesCommand(model));
        return Ok(result);
    }

    // public async Task<IActionResult> RefreshTokenAsync()
    // {
    //     try
    //     {
    //         await _ICreateToken.RefreshToken();
    //         return new OkObjectResult(new { Message = "Token refreshed successfully", MessageCode = 200 });
    //     }
    //     catch (Exception ex)
    //     {
    //         return new BadRequestObjectResult(new { Message = ex.Message, MessageCode = 400 });
    //     }
    // }
}
