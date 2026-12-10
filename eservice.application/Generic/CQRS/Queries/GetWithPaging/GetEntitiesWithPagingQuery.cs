using core.Abstractions;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using MediatR;

public record GetEntitiesWithPagingQuery<TEntity, TModel, TFilter>(
    PagingAndSortingParams PagingAndSortingParams,
    TFilter Filter
) : IRequest<PaginatedResult<TModel>>
    where TEntity : class, IEntityMarker
    where TFilter : BaseFilterParams, IFilterMarker
    where TModel : IModelMarker;
