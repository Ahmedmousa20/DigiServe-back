using core.Abstractions;
using MediatR;

namespace services.Generic.CQRS.Queries.GetAll;

public class GetAllEntitiesQuery<TEntity, TModel> : IRequest<IEnumerable<TModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
