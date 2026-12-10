using AutoMapper;
using core.Abstractions;
using Infrastructure.Interfaces;
using MediatR;

namespace services.Generic.CQRS.Queries.GetActive;

internal sealed class GetActiveHandler<TEntity, TModel>(
    IGenericRepository<TEntity> repository,
    IMapper mapper
) : IRequestHandler<GetActiveQuery<TEntity, TModel>, IEnumerable<TModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<IEnumerable<TModel>> Handle(
        GetActiveQuery<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        var entities = await repository.GetActiveAsync(request.IsActive, cancellationToken);
        return mapper.Map<IEnumerable<TModel>>(entities);
    }
}
