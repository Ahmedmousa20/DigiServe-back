namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/terms-and-conditions")]
public class TermsAndConditionsController(IMediator mediator)
    : GenericController<TermsAndConditions, TermsAndConditionsModel, TermsAndConditionsFilterParams>(mediator)
{
    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] TermsAndConditionsModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto, cancellationToken);
    }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> PutAsync(
        [FromBody] TermsAndConditionsModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto, cancellationToken);
    }
}
