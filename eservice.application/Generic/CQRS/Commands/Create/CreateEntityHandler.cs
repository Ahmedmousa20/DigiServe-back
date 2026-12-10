using AutoMapper;
using core.Abstractions;
using Infrastructure.Interfaces;
using MediatR;

namespace Services.Generic.CQRS;

public class CreateEntityHandler<TEntity, TModel>(
    IMapper mapper,
    IGenericRepository<TEntity> repository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CreateEntityCommand<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(CreateEntityCommand<TEntity, TModel> request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<TEntity>(request.Model);
        var createdEntity = await repository.AddAsync(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<TModel>(createdEntity);
    }
}
