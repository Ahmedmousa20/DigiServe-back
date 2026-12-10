using services.Modules.Setting.NonObjection.Queries;

namespace api.Controllers.Modules.Setting;

[Route("api/non-objection")]
[ApiController]
public class NonObjectionController : GenericController<NonObjection, NonObjectionModel, NonObjectionFilterParam>
{
    public NonObjectionController(IMediator mediator)
        : base(mediator) { }

    #region get-with-pagination
    [HttpPost("pagination")]
    [AllowAnonymous]
    public override async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] NonObjectionFilterParam model,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PaginatedResult<NonObjectionModel>>.Success(
                await _mediator.Send(new GetPaginatedByLinqQuery(pagingAndSortingParams, model), cancellationToken)
            )
        );

    #endregion
}
