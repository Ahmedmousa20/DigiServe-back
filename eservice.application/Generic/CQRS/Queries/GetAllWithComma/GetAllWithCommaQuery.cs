using core.Abstractions;
using MediatR;

namespace services.Generic.CQRS.Queries.GetAllWithComma;

public class GetAllWithCommaQuery<TEntity, TModel, TFilter> : IRequest<string>
    where TFilter : class, IFilterMarker
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public GetAllWithCommaQuery(TFilter filter) => Filter = filter;

    public TFilter Filter { get; }
}
