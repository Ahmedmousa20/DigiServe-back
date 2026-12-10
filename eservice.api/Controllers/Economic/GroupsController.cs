using System.Net;
using core.Entities.EconomicClassification;
using core.FilterParamsModels.EconomicClassification;
using core.Models.EconomicClassification;
using services.Modules.EconomicClassification.Query;

namespace api.Controllers.Economic;

[Route("api/group")]
[ApiController]
public class GroupController
    : GenericController<ClassificationGroup, ClassificationGroupModel, CalssificationGroupFilterParamas>
{
    public GroupController(IMediator mediator)
        : base(mediator) { }

    [HttpGet("GetGroupingBySectionId")]
    public async Task<ActionResult> GetGroupingBySectionId(int sectionId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetGroupBySectionIdQuery(sectionId), ct);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
