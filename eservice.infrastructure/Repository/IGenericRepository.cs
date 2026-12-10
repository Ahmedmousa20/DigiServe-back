using System.Linq.Expressions;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Interfaces;

public interface IGenericRepository<TEntity>
    where TEntity : class
{
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsyncForStringKeys(string id);
    Task<IEnumerable<TEntity>> FindByConditionAsync(Expression<Func<TEntity, bool>> filter);
    Task<TEntity> FindByConditionAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default
    );
    IEnumerable<TEntity> FindByConditionNotAsync(Expression<Func<TEntity, bool>> filter);
    IQueryable<TEntity> GetAll();
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<IEnumerable<TEntity>> GetWithIncludesAndConditionAsync(
        Expression<Func<TEntity, bool>>? condition = null,
        params Expression<Func<TEntity, object>>[] includes
    );

    Task<IEnumerable<TEntity>> GetWithIncludesAndConditionAsync(
        Expression<Func<TEntity, bool>>? condition = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includes
    );
    Task<ICollection<TEntity>> AddRangeAsync(ICollection<TEntity> entityList);
    Task<IEnumerable<TEntity>> UpdateRange(IEnumerable<TEntity> entityList);
    void RemoveRange(IEnumerable<TEntity> entityList);
    EntityEntry<TEntity> Entry(TEntity entity);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
    Task<TEntity> GetByFilterAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default
    );
    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes,
        CancellationToken cancellationToken = default
    );
    Task<IEnumerable<TEntity>> GetActiveAsync(bool? isActive = true, CancellationToken cancellationToken = default);
    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>> expression,
        CancellationToken cancellationToken = default
    );
    public Task<int> CountAsync(CancellationToken cancellationToken = default);
    IQueryable<TEntity> Query();
    Task<TEntity> FindByConditionAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes,
        CancellationToken cancellationToken = default
    );

    Task<int> ExecuteDeleteAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default);

    Task<PaginatedResult<TEntity>> PaginateAsync(
        PagingAndSortingParams paging,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        Expression<Func<TEntity, bool>> filter = null,
        CancellationToken cancellationToken = default
    );
    Task<IQueryable<TEntity>> SetEntity();
}
