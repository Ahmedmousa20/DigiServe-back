using AutoMapper;
using core.Abstractions;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Generic.CQRS.Queries.GetAll;

public class GetAllEntitiesHandler<TEntity, TModel>(IGenericRepository<TEntity> repository, IMapper mapper)
    : IRequestHandler<GetAllEntitiesQuery<TEntity, TModel>, IEnumerable<TModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<IEnumerable<TModel>> Handle(
        GetAllEntitiesQuery<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        var entities = await repository.GetAllAsync();
        return mapper.Map<IEnumerable<TModel>>(entities);
    }
}
