namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/contact-us")]
public class ContactUsController : GenericController<ContactUs, ContactUsModel, ContactUsFilterParams>
{
    public ContactUsController(IMediator mediator)
        : base(mediator) { }
}
