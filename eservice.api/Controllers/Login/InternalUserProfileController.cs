using System.Net;
using core.Entities.Auth;
using core.FilterParamsModels.Auth;
using core.Models.Login;
using services.Modules.Authentication.Commands;
using services.Modules.Authentication.Commands.UpdateInternalUserProfile;

namespace api.Controllers.Login;

[Route("api/internal-user")]
[ApiController]
public class InternalUserProfileController
    : GenericController<InternalUserProfile, InternalUserProfileModel, InternalUserProfileFilterParams>
{
    public InternalUserProfileController(IMediator mediator)
        : base(mediator) { }

    public override async Task<IActionResult> PostAsync(
        [FromBody, Required] InternalUserProfileModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new AddInternalUserProfileCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }

    /// <summary>
    /// Disabled in favour of <see cref="UpdateAsync"/>, which takes the update-only payload.
    /// The base action is suppressed so both do not compete for PUT api/internal-user.
    /// </summary>
    [NonAction]
    public override Task<IActionResult> PutAsync(
        [FromBody, Required] InternalUserProfileModel model,
        CancellationToken cancellationToken = default
    ) => throw new NotSupportedException();

    [HttpPut]
    public async Task<IActionResult> UpdateAsync(
        [FromBody, Required] UpdateInternalUserProfileModel model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new UpdateInternalUserProfileCommand(model), cancellationToken);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }






}
