using services.Modules.Admin.Master.Rate.Queries.GetRateStatistics;

namespace api.Controllers.Modules.Master;

[ApiController]
[Route("api/rate")]
public class RateController(IMediator mediator) : GenericController<Rate, RateModel, RateFilterParams>(mediator)
{
    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PostAsync(
        [FromBody] RateModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PostAsync(dto, cancellationToken);
    }

    //[Authorize(Roles = UserRoles.SystemAdministrator)]
    public override async Task<IActionResult> PutAsync(
        [FromBody] RateModel dto,
        CancellationToken cancellationToken = default
    )
    {
        return await base.PutAsync(dto, cancellationToken);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetRateStatistics(
        DateTime? creationDate,
        CancellationToken cancellationToken = default
    )
    {
        var stats = await _mediator.Send(new GetRateStatisticsQuery(creationDate), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: stats));
    }
}
