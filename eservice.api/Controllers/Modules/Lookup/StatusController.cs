namespace WebApi.Controllers.Admin.Lookup;

[ApiController]
[Route("api/status")]
[Authorize(Roles = UserRoles.Internal.Admin)]
public class StatusController : GenericController<Status, StatusModel, StatusFilterParams>
{
    public StatusController(IMediator mediator)
        : base(mediator) { }
}
