namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/faqs")]
public class FaqsController : GenericController<Faq, FaqModel, FaqFilterParams>
{
    public FaqsController(IMediator mediator)
        : base(mediator) { }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] FaqModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto, cancellationToken);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PutAsync(
        [FromBody] FaqModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto, cancellationToken);
    }
}
