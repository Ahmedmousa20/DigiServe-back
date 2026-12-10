using core.Abstractions;
using Core.Models.Generic;
using MediatR;

namespace services.Generic.CQRS.Queries.Lookup;

public class LookupQuery<TEntity, TModel>() : IRequest<IEnumerable<BaseLookupModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
