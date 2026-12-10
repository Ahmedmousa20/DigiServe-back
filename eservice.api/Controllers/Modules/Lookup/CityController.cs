namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/cities")]
public class CitysController : GenericController<City, CityModel, CityFilterParams>
{
    public CitysController(IMediator mediator)
        : base(mediator) { }

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override Task<IActionResult> PostAsync(
        [FromBody, Required] CityModel model,
        CancellationToken cancellationToken = default
    ) => base.PostAsync(model, cancellationToken);

    [Authorize(Roles = UserRoles.Internal.Admin)]
    public override Task<IActionResult> PutAsync(
        [FromBody, Required] CityModel model,
        CancellationToken cancellationToken = default
    ) => base.PutAsync(model, cancellationToken);
}
