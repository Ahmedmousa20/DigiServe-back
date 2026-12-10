using core.Abstractions;
using Core.FilterParamsModels;
using Infrastructure.Interfaces;
using MediatR;
using Services.Generic;
using Services.Helper.ConnectionSP;
using services.Utilities;

namespace services.Generic.CQRS.Queries.GetPagingSP;

public class GetWithPagingSPHandler<TEntity, TModel, TFilter>(
    IGenericService<TEntity, TModel, IGenericRepository<TEntity>, TFilter> service
) : IRequestHandler<GetWithPagingSPQuery<TEntity, TModel, TFilter>, string>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
    where TFilter : BaseFilterParams, IFilterMarker
{
    public async Task<string> Handle(
        GetWithPagingSPQuery<TEntity, TModel, TFilter> request,
        CancellationToken cancellationToken
    )
    {
        var parameters = StoredProcedureUtilies.BuildStoredProcedureParameters(
            request.PagingAndSortingParams,
            request.Filter
        );
        var procedureName = StoredProcedureUtilies.BuildStoredProcedureName(
            request.Filter?.Schema,
            typeof(TEntity).Name
        );
        var result = ConnectionSP.ExcuteStoreProcedure(procedureName, parameters);
        return result.SerializeObject();
    }
}
