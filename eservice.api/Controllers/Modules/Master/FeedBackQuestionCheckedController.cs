namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/feedback-question-checked")]
public class FeedBackQuestionCheckedController
    : GenericBaseController<
        FeedBackQuestionChecked,
        FeedBackQuestionCheckedModel,
        IFeedBackQuestionCheckedService,
        FeedBackQuestionCheckedFilterParams
    >
{
    public FeedBackQuestionCheckedController(IFeedBackQuestionCheckedService service)
        : base(service) { }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> Post([FromBody] FeedBackQuestionCheckedModel dto)
    {
        return await base.Post(dto);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> Put([FromBody] FeedBackQuestionCheckedModel dto)
    {
        return await base.Put(dto);
    }
}
