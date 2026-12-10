using AutoMapper;
using core.Abstractions;
using Core.Exceptions;
using infra.UserContext;
using Infrastructure.Interfaces;
using MediatR;
using Services.Error;

namespace Application.Common.Queries;

public class GetEntityByIdHandler<TEntity, TModel>(
    IGenericRepository<TEntity> repository,
    IUserContext userContext,
    IMapper mapper
) : IRequestHandler<GetEntityByIdQuery<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(GetEntityByIdQuery<TEntity, TModel> request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id);
        if (entity == null)
            throw new NotFoundException(ErrorMessages.NotFound);
        return mapper.Map<TModel>(entity);
    }
}
