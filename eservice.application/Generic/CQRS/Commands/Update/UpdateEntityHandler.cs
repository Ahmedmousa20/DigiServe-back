using System.Data;
using AutoMapper;
using core.Abstractions;
using Infrastructure.Interfaces;
using MediatR;

namespace Application.Common.Commands;

public class UpdateEntityHandler<TEntity, TModel>(
    IGenericRepository<TEntity> repository,
    IMapper mapper,
    IUnitOfWork unitOfWork
) : IRequestHandler<UpdateEntityCommand<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(UpdateEntityCommand<TEntity, TModel> request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(
            IsolationLevel.Snapshot,
            cancellationToken
        );
        var entityId = GetEntityId(request.Model);
        var existingEntity = await GetExistingEntityById(entityId);
        mapper.Map(request.Model, existingEntity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync();

        return mapper.Map<TModel>(existingEntity);
    }

    object GetEntityId(TModel model)
    {
        var idProperty = typeof(TModel).GetProperty("Id");
        if (idProperty != null)
        {
            return idProperty.GetValue(model);
        }
        return null;
    }

    async Task<TEntity> GetExistingEntityById(object id)
    {
        if (id is int intId)
        {
            return await repository.GetByIdAsync(intId);
        }
        else if (id is string stringId)
        {
            return await repository.GetByIdAsyncForStringKeys(stringId);
        }

        return null;
    }
}
