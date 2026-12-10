using core.Abstractions;
using MediatR;

namespace Application.Common.Commands;

public sealed record DeleteEntityCommand<TEntity, TModel> : IRequest<TModel>
    where TEntity : class, IEntityMarker
{
    public int Id { get; }

    public DeleteEntityCommand(int id)
    {
        Id = id;
    }
}
