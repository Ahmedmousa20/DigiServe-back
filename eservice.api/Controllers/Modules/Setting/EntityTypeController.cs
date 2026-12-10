namespace api.Controllers.Modules.Setting;

[Route("api/entity-type")]
[ApiController]
public class EntityTypeController : GenericController<EntityType, EntityTypeModel, EntityTypeFilterParams>
{
    public EntityTypeController(IMediator mediator)
        : base(mediator) { }
}
