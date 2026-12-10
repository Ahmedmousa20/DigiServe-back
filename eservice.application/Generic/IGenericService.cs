using System.Linq.Expressions;
using Core.FilterParamsModels;
using Core.Models.Generic;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;

namespace Services.Generic;

public interface IGenericService<TEntity, TDto, TRepository, TFilter>
    where TEntity : class
    where TDto : class
    where TFilter : BaseFilterParams
    where TRepository : IGenericRepository<TEntity>
{
    string GetAllWithPaging(PagingAndSortingParams pagingAndSortingParams, TFilter model);
    string GetAllWithByIdsSplitedbyComma(TFilter model);
    Task<PaginatedResult<TDto>> GetAllWithPagingAsync(
        PagingAndSortingParams pagingAndSortingParams,
        TFilter model
    );
    Task<PaginatedResult<TProjection>> GetAllWithPagingAndProjectionAsync<TProjection>(
        PagingAndSortingParams pagingAndSortingParams,
        TFilter model,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, TProjection>> projectionFunc = null
    )
        where TProjection : class;
    Task<IEnumerable<TReturnModel>> GetAllAsCustomModelAsync<TReturnModel>(
        TFilter model = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, TReturnModel>> projectionFunc = null
    )
        where TReturnModel : class;
    Task<IEnumerable<BaseLookupModel>> GetAllAsLookupAsync(
        TFilter model = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, BaseLookupModel>> projectionFunc = null
    );
    Task<IEnumerable<TDto>> GetAllAsync();
    Task<TDto> GetByIdAsync(int id);
    Task<TDto> GetByIdAsyncForStringKeys(string id);
    Task<TDto> AddAsync(TDto dto);
    Task<TDto> UpdateAsync(TDto dto);
    Task DeleteAsync(int id);

    // Bulk Operations
    Task<IEnumerable<TDto>> AddRangeAsync(IEnumerable<TDto> dtos);
    Task<IEnumerable<TDto>> UpdateRangeAsync(IEnumerable<TDto> dtos);
}
