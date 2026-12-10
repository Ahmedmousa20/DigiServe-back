using core.Abstractions;
using MediatR;

namespace services.Generic.CQRS.Queries.GetActive;

public sealed record GetActiveQuery<TEntity, TModel>(bool? IsActive) : IRequest<IEnumerable<TModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
