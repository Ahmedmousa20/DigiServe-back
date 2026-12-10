using core.Entities.Setting.Links;

namespace api.Controllers.Modules.Setting;

[Route("api/social_links")]
[ApiController]
public class LinksController : GenericController<SocialMediaLinks, LinksModel, LinksFilterParam>
{
    public LinksController(IMediator mediator)
        : base(mediator) { }
}
