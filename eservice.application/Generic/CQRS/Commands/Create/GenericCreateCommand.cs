using core.Abstractions;
using MediatR;

namespace Services.Generic.CQRS;

public sealed record CreateEntityCommand<TEntity, TModel> : IRequest<TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public TModel Model { get; }

    public CreateEntityCommand(TModel model)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
    }
}
