using api.Filters;
using Application.Common.Commands;
using Application.Common.Queries;
using core.Abstractions;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using Core.Models.Generic;
using services.Generic.CQRS.Queries.GetAll;
using services.Generic.CQRS.Queries.GetAllWithComma;
using services.Generic.CQRS.Queries.GetDraft;
using services.Generic.CQRS.Queries.GetPaged;
using services.Generic.CQRS.Queries.GetPagingSP;
using services.Generic.CQRS.Queries.Lookup;
using Services.Generic.CQRS;

namespace api.Controllers.GenericBase;

[Route("api/[controller]")]
[ApiController]
public class GenericController<TEntity, TModel, TFilter> : ControllerBase
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
    where TFilter : BaseFilterParams, IFilterMarker
{
    protected IMediator _mediator;

    public GenericController(IMediator mediator) => _mediator = mediator;

    #region routes
    #endregion

    #region post
    [HttpPost()]
    [RoleForType]
    public virtual async Task<IActionResult> PostAsync(
        [Required][FromBody] TModel model,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            new ApiResponse(
                (int)StatusCodeValue.Success,
                data: await _mediator.Send(new CreateEntityCommand<TEntity, TModel>(model), cancellationToken)
            )
        );
    #endregion

    #region put
    [HttpPut]
    public virtual async Task<IActionResult> PutAsync(
        [Required][FromBody] TModel model,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            new ApiResponse(
                (int)StatusCodeValue.Success,
                data: await _mediator.Send(new UpdateEntityCommand<TEntity, TModel>(model), cancellationToken)
            )
        );
    #endregion

    #region delete
    [HttpDelete("{id:int}")]
    public virtual async Task<IActionResult> Delete(
        [Required][FromRoute] int id,
        CancellationToken cancellationToken = default
    )
    {
        await _mediator.Send(new DeleteEntityCommand<TEntity, TModel>(id), cancellationToken);
        return Ok();
    }
    #endregion

    #region get-by-id
    [HttpGet("{id:int}")]
    public virtual async Task<IActionResult> Get(
        [Required][FromRoute] int id,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(new GetEntityByIdQuery<TEntity, TModel>(id));
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }
    #endregion

    #region get-with-pagination

    [HttpPost("pagination")]
    [RoleForType]
    public virtual async Task<IActionResult> GetWithPagingAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] TFilter model,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PaginatedResult<TModel>>.Success(
                await _mediator.Send(
                    new GetEntitiesWithPagingQuery<TEntity, TModel, TFilter>(pagingAndSortingParams, model),
                    cancellationToken
                )
            )
        );
    #endregion
    #region get-paged
    [HttpPost("getPaged")]
    [JsonIgnoreDefaults]
    public virtual async Task<IActionResult> GetPagedAsync(
        [FromBody] PagedRequest pagedRequest,
        CancellationToken cancellationToken = default
    ) =>
        Ok(
            ApiResponse<PagedResult<TModel>>.Success(
                await _mediator.Send(new GetPagedQuery<TEntity, TModel>(pagedRequest), cancellationToken)
            )
        );
    #endregion

    #region get-with-comma-sep
    [HttpPost("get-with-ids-splited-by-comma")]
    [AllowAnonymous]
    public virtual async Task<IActionResult> GetAllWithByIdsSplitedbyComma(
        [FromBody] TFilter filter,
        CancellationToken cancellationToken = default
    )
    {
        var query = new GetAllWithCommaQuery<TEntity, TModel, TFilter>(filter);
        var result = await _mediator.Send(query, cancellationToken);
        var apiResponse = Services.Constants.Constants.GetGenericResponseFromSpWithPaging(result);
        return Ok(apiResponse);
    }
    #endregion

    #region get-all
    [HttpGet]
    public virtual async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetAllEntitiesQuery<TEntity, TModel>(), cancellationToken);
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }
    #endregion

    #region get-with-paging-sp

    [HttpPost("get-with-paging-sp")]
    public virtual async Task<IActionResult> GetWithPagingSPAsync(
        [FromQuery] PagingAndSortingParams pagingAndSortingParams,
        [FromBody] TFilter model,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(
            new GetWithPagingSPQuery<TEntity, TModel, TFilter>(model, pagingAndSortingParams),
            cancellationToken
        );
        var apiResponse = Services.Constants.Constants.GetGenericResponseFromSpWithPaging(result);
        return Ok(apiResponse);
    }
    #endregion

    #region lookup
    [HttpGet("lookup")]
    public virtual async Task<ActionResult<IEnumerable<BaseLookupModel>>> GetAsLookup(
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new LookupQuery<TEntity, TModel>(), cancellationToken);
        var apiResponse = ApiResponse<IEnumerable<BaseLookupModel>>.Success(result);
        return Ok(apiResponse);
    }
    #endregion

    #region active
    [HttpGet("active")]
    public virtual async Task<ActionResult<ApiResponse>> GetActiveAsync(
        bool? isActive = true,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _mediator.Send(new GetActiveQuery<TEntity, TModel>(isActive));
        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: result));
    }
    #endregion

    #region draft

    [HttpGet("draft/{requestNumber}")]
    public virtual async Task<IActionResult> GetDraft(
        [Required][FromRoute] string requestNumber,
        CancellationToken cancellationToken = default
    )
    {
        var model = await _mediator.Send(new GetDraftQuery<TModel>(requestNumber), cancellationToken);

        return Ok(new ApiResponse((int)StatusCodeValue.Success, data: model));
    }



    #endregion
}
