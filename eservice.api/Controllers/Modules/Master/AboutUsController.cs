namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/about-us")]
public class AboutUsController : GenericController<AboutUs, AboutUsModel, AboutUsFilterParams>
{
    public AboutUsController(IMediator mediator)
        : base(mediator) { }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] AboutUsModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto, cancellationToken);
    }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override async Task<IActionResult> PutAsync(
        [FromBody] AboutUsModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto, cancellationToken);
    }
}
