using System.Net;
using api.Extensions.ServiceCollection;
// using api.Extensions.ServiceCollection; // unused while rate limiting is disabled
using core.FilterParamsModels.Auth;
using core.FilterParamsModels.Login;
using core.Models.Auth;
using Microsoft.AspNetCore.RateLimiting;
// using Microsoft.AspNetCore.RateLimiting; // unused while rate limiting is disabled
using services.Modules.Admin.Login.Commands.ChangePassword;
using services.Modules.Admin.Login.Commands.Update;
using services.Modules.Admin.Login.Queries;
using services.Modules.Authentication.Commands.AddUserProfile;
using services.Modules.Authentication.Queries.GetUsersByRoleIds;
using services.Modules.Authentication.Queries.ListEmployees;
using services.Modules.Authentication.Queries.ListInternalUsers;

namespace api.Controllers.Login;

[Route("api/user-profile")]
[ApiController]
public class UserProfileController : GenericController<UserProfile, UserProfileModel, UserProfileFilterParams>
{
    public UserProfileController(IMediator mediator)
        : base(mediator) { }

    [Authorize]
    [HttpPut("password")]
    [EnableRateLimiting(RateLimitExtensions.SecurityRateLimitPolicyName)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] core.Models.Login.ChangePasswordModel model,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new ChangePasswordCommand(model), cancellationToken);
        return Ok(new { message = "Password changed successfully" });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetUserProfileQuery(), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    public override async Task<IActionResult> PutAsync(
        [FromBody, Required] UserProfileModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateUserProfileCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("external-users")]
    public async Task<IActionResult> GetExternalUserProfileAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] UserProfileFilterParams model,
        CancellationToken cancellationToken = default
    )
    {
        model.IsIndividual = true;

        return await base.GetWithPagingAsync(pagingAndSortingParams, model, cancellationToken);
    }

    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] UserProfileModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new AddUserProfileCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpGet("users-by-role-ids")]
    public async Task<IActionResult> GetExternalUserProfileAsync(
        [FromQuery] string[] RoleIds,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetUsersByRoleIdsQuery(RoleIds), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    [HttpPost("employees/list")]
    public virtual async Task<IActionResult> GetWithPagingAsync(
        [FromBody] ListEmpoyeesFilter filter,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PaginatedResult<ListEmployeesResultModel>>.Success(
                await _mediator.Send(new ListEmployeesQuery(filter), cancellationToken)
            )
        );

    [Authorize]
    [HttpPost("internal-users")]
    public async Task<IActionResult> GetInternalUsersAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] InternalUserProfileFilterParams filter,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PaginatedResult<core.Models.Login.InternalUserProfileModel>>.Success(
                await _mediator.Send(new ListInternalUsersQuery(pagingAndSortingParams, filter), cancellationToken)
            )
        );
}
