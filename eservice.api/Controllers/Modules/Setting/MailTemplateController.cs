namespace api.Controllers.Modules.Setting;

[Route("api/mail-template")]
[ApiController]
public class MailTemplateController : GenericController<MailTemplate, MailTemplateModel, MailTemplateFilterParam>
{
    public MailTemplateController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("{messageTypeId:int}/parameters")]
    public async Task<IActionResult> GetMailTemplateParametersByMessageTypeId(
        [Required][FromRoute] int messageTypeId,
        CancellationToken cancellationToken = default
    ) => Ok(await _mediator.Send(new GetMailTemplateParameterQuery(messageTypeId), cancellationToken));
}
