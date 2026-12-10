using core.Abstractions;
using MediatR;

namespace Application.Common.Commands;

public class UpdateEntityCommand<TEntity, TModel> : IRequest<TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public TModel Model { get; }

    public UpdateEntityCommand(TModel model)
    {
        Model = model;
    }
}
