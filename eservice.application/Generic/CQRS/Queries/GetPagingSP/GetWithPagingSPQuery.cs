using core.Abstractions;
using Core.FilterParamsModels;
using MediatR;

namespace services.Generic.CQRS.Queries.GetPagingSP;

public sealed class GetWithPagingSPQuery<TEntity, TModel, TFilter> : IRequest<string>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
    where TFilter : BaseFilterParams, IFilterMarker
{
    public GetWithPagingSPQuery(TFilter filter, PagingAndSortingParams pagingAndSortingParams)
    {
        Filter = filter;
        PagingAndSortingParams = pagingAndSortingParams;
    }

    public TFilter Filter { get; }
    public PagingAndSortingParams PagingAndSortingParams { get; }
}
