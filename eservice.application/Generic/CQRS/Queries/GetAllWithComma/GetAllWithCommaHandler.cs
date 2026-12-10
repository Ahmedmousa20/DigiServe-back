using core.Abstractions;
using Core.FilterParamsModels;
using Infrastructure.Interfaces;
using MediatR;
using Services.Generic;
using Services.Helper.ConnectionSP;
using services.Utilities;

namespace services.Generic.CQRS.Queries.GetAllWithComma;

public class GetAllWithCommaHandler<TEntity, TModel, TFilter>(
    IGenericService<TEntity, TModel, IGenericRepository<TEntity>, TFilter> service
) : IRequestHandler<GetAllWithCommaQuery<TEntity, TModel, TFilter>, string>
    where TFilter : BaseFilterParams, IFilterMarker
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<string> Handle(
        GetAllWithCommaQuery<TEntity, TModel, TFilter> request,
        CancellationToken cancellationToken
    )
    {
        service.GetAllWithByIdsSplitedbyComma(request.Filter);
        var parameters = request.Filter.BuildStoredProcedureParametersForGetIdsSplited();
        var result = ConnectionSP.ExcuteStoreProcedure(request.Filter?.Schema!, parameters);
        return result.SerializeObject();
    }
}
