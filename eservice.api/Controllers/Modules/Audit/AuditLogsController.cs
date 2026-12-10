using core.FilterParamsModels.Audit;
using core.Models.Audit;
using services.Modules.Audit.AuditLogs.Queries.GetAuditLog;
using services.Modules.Audit.AuditLogs.Queries.GetAuditLogs;

namespace api.Controllers.Modules.Audit;

// Read-only: rows are written by IAuditLogService inside the audited handlers. Admin only,
// because the before/after snapshots hold personal data.
[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = UserRoles.Internal.Admin)]
public class AuditLogsController(IMediator mediator) : ControllerBase
{
    [HttpPost("paging")]
    public async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] AuditLogFilterParams? model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await mediator.Send(
            new GetAuditLogsQuery(pagingAndSortingParams, model ?? new AuditLogFilterParams()),
            cancellationToken
        );
        return Ok(ApiResponse<PaginatedResult<AuditLogModel>>.Success(result));
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetByIdAsync([FromRoute] long id, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new GetAuditLogQuery(id), cancellationToken);
        return Ok(ApiResponse<AuditLogModel>.Success(result));
    }
}
