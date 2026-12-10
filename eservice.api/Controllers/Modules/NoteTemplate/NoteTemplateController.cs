using core.Entities.NoteTemplate;
using core.Models.NoteTemplate;

[Route("api/[controller]")]
[ApiController]
public class NoteTemplateController : GenericController<NoteTemplate, NoteTemplateModel, BaseFilterParams>
{
    public NoteTemplateController(IMediator mediator)
        : base(mediator) { }
}
