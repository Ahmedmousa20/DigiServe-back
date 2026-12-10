using System.Linq.Expressions;
using core.Entities.Master;
using core.Extensions;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using infra.Utilities;
using Infrastructure.Interfaces;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Query;

namespace Infrastructure.Repository;

public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    where TEntity : class
{
    protected ApplicationDBContext context;

    public GenericRepository(ApplicationDBContext context) => this.context = context;

    public async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await context.Set<TEntity>().AsNoTracking().ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await context.Set<TEntity>().FindAsync(id);
        return entity;
    }

    public async Task<TEntity?> GetByIdAsyncForStringKeys(string id)
    {
        return await context.Set<TEntity>().FindAsync(id);
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await context.Set<TEntity>().AddAsync(entity, cancellationToken);
        return entity;
    }

    public void Update(TEntity entity)
    {
        context.Set<TEntity>().Update(entity);
    }

    public void Remove(TEntity entity)
    {
        context.Set<TEntity>().Remove(entity);
    }

    public async Task<IEnumerable<TEntity>> FindByConditionAsync(Expression<Func<TEntity, bool>> expression)
    {
        return await context.Set<TEntity>().AsNoTracking().Where(expression).ToListAsync();
    }

    public IEnumerable<TEntity> FindByConditionNotAsync(Expression<Func<TEntity, bool>> expression)
    {
        return context.Set<TEntity>().AsNoTracking().Where(expression).ToList();
    }

    public async Task<IEnumerable<TEntity>> GetWithIncludesAndConditionAsync(
        Expression<Func<TEntity, bool>>? condition = null,
        params Expression<Func<TEntity, object>>[] includes
    )
    {
        IQueryable<TEntity> query = context.Set<TEntity>();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        if (condition is not null)
            return await query.Where(condition).ToListAsync();
        else
            return await query.ToListAsync();
    }

    public async Task<IEnumerable<TEntity>> GetWithIncludesAndConditionAsync(
        Expression<Func<TEntity, bool>>? condition = null,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, object>>[] includes
    )
    {
        IQueryable<TEntity> query = context.Set<TEntity>();

        foreach (var include in includes)
            query = query.Include(include);

        if (condition is not null)
            query = query.Where(condition);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<ICollection<TEntity>> AddRangeAsync(ICollection<TEntity> entityList)
    {
        await context.AddRangeAsync(entityList);
        return entityList;
    }

    public async Task<IEnumerable<TEntity>> UpdateRange(IEnumerable<TEntity> entityList)
    {
        context.UpdateRange(entityList);
        return entityList;
    }

    public void RemoveRange(IEnumerable<TEntity> entityList)
    {
        context.RemoveRange(entityList);
    }

    public IQueryable<TEntity> Query() => context.Set<TEntity>().AsQueryable();

    #region Query Methods
    public IQueryable<TEntity> GetAll()
    {
        return context.Set<TEntity>().AsQueryable();
    }
    public async Task<IQueryable<TEntity>> SetEntity()
    {
        return context.Set<TEntity>();
    }

    public EntityEntry<TEntity> Entry(TEntity entity)
    {
        return context.Entry(entity); // <-- Here's your Entry() method
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> expression,
        CancellationToken cancellationToken = default
    ) => context.Set<TEntity>().AnyAsync(expression, cancellationToken);

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>> expression,
        CancellationToken cancellationToken = default
    ) => context.Set<TEntity>().CountAsync(expression, cancellationToken);

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
        context.Set<TEntity>().AnyAsync(cancellationToken);

    public async Task<TEntity> GetByFilterAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Set<TEntity>().FirstOrDefaultAsync(filter);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<TEntity>().AsQueryable();

        if (filter != null)
            query = query.Where(filter);

        if (includes != null)
            query = includes(query);

        return await query.AnyAsync(filter, cancellationToken);
    }

    public async Task<TEntity> FindByConditionAsync(
        Expression<Func<TEntity, bool>> filter,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<TEntity>().AsQueryable();

        if (filter != null)
            query = query.Where(filter);

        if (includes != null)
            query = includes(query);

        return await query.FirstOrDefaultAsync(filter, cancellationToken);
    }

    public async Task<IEnumerable<TEntity>> GetActiveAsync(
        bool? isActive = true,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<TEntity>().AsQueryable();
        if (isActive.HasValue)
        {
            query = query?.Where(entity =>
                (bool)EF.Property<object>(entity, nameof(PrivacyPolicy.IsActive)) == isActive.Value
            );
        }
        return await query.ToListAsync(cancellationToken);
    }

    public Task<TEntity> FindByConditionAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default
    ) => context.Set<TEntity>().FirstOrDefaultAsync(filter, cancellationToken);

    public async Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        await context.Set<TEntity>().CountAsync(cancellationToken);

    public async Task<int> ExecuteDeleteAsync(
        Expression<Func<TEntity, bool>> filter,
        CancellationToken cancellationToken = default
    )
    {
        return await context.Set<TEntity>().Where(filter).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<PaginatedResult<TEntity>> PaginateAsync(
        PagingAndSortingParams paging,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>> includes = null,
        Expression<Func<TEntity, bool>> filter = null,
        CancellationToken cancellationToken = default
    )
    {
        var query = context.Set<TEntity>().AsQueryable().AsNoTracking();

        if (filter.HasValue())
            query = query.Where(filter);

        if (includes.HasValue())
            query = includes(query);

        var totalCount = await query.CountAsync(cancellationToken);

        var pagingQuery = query.Paginate(paging.PageNumber, paging.PageSize);

        var list = await pagingQuery.ToListAsync(cancellationToken);

        return new PaginatedResult<TEntity>()
        {
            List = list,
            PaginationInfo = new PagingInfo()
            {
                PageSize = paging.PageSize,
                TotalItems = list.Count,
                CurrentPage = paging.PageNumber,
            },
        };
    }

    #endregion
}
