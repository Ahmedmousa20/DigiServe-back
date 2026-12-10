namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/privacy-policy")]
public class PrivacyPolicyController : GenericController<PrivacyPolicy, PrivacyPolicyModel, PrivacyPolicyFilterParams>
{
    public PrivacyPolicyController(IMediator mediator)
        : base(mediator) { }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] PrivacyPolicyModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto, cancellationToken);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PutAsync(
        [FromBody] PrivacyPolicyModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto, cancellationToken);
    }

    [HttpGet("active")]
    [ApiExplorerSettings(IgnoreApi = false)]
    public override async Task<ActionResult<ApiResponse>> GetActiveAsync(
        bool? isActive = true,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetActiveQuery<PrivacyPolicy, PrivacyPolicyModel>(isActive));
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }
}
