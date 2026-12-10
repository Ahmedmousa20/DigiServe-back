namespace api.Controllers.Modules.Lookup;

[Route("api/lookup-type"), AllowAnonymous]
[ApiController]
public class LookupTypeController : GenericController<LookupType, LookupTypeModel, LookupTypeFilterParam>
{
    public LookupTypeController(IMediator mediator)
        : base(mediator) { }

    [HttpGet]
    [AllowAnonymous]
    public override Task<IActionResult> GetAll(CancellationToken cancellationToken = default) => base.GetAll(cancellationToken);
}
