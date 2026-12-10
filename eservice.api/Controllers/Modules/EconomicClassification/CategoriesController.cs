using System.Net;
using core.Entities.EconomicClassification;
using core.FilterParamsModels.EconomicClassification;
using core.Models.EconomicClassification;
using services.Modules.EconomicClassification.Query;

namespace api.Controllers.Modules.EconomicClassification;

[Route("api/categories")]
[ApiController]
public class CategoriesController(IMediator mediator)
    : GenericController<Category, CategoryModel, CategoryFilterParams>(mediator)
{
    [HttpGet("GetCategoryByGroupId")]
    public async Task<ActionResult> GetCategoryByGroupId(int groupId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCategoryByGroupIdQuery(groupId), ct);
        return Ok(new ApiResponse((int)HttpStatusCode.OK, data: result));
    }
}
