using core.Abstractions;
using MediatR;

namespace Application.Common.Queries;

public class GetEntityByIdQuery<TEntity, TModel> : IRequest<TModel>
    where TModel : class, IModelMarker
    where TEntity : class, IEntityMarker
{
    public int Id { get; }

    public GetEntityByIdQuery(int id)
    {
        Id = id;
    }
}
