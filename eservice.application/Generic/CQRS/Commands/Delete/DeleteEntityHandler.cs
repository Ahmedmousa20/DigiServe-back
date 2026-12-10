using core.Abstractions;
using Infrastructure.Interfaces;
using MediatR;

namespace Application.Common.Commands;

public class DeleteEntityHandler<TEntity, TModel>(
    IUnitOfWork unitOfWork,
    IGenericRepository<TEntity> repository
) : IRequestHandler<DeleteEntityCommand<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(
        DeleteEntityCommand<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        var entity = await repository.GetByIdAsync(request.Id);
        repository.Remove(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return default!;
    }
}
