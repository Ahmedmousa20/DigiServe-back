using core.Abstractions;
using core.Models.SharedModels.Requests.PagedRequest;
using core.Models.SharedModels.Response.GetPagedResult;
using MediatR;

namespace services.Generic.CQRS.Queries.GetPaged;
public record GetPagedQuery<TEntity, TModel>(
PagedRequest pagedRequest,
Type? PolicyType = null

    )
    : IRequest<PagedResult<TModel>>
    where TEntity : class, IEntityMarker
    where TModel : IModelMarker;
