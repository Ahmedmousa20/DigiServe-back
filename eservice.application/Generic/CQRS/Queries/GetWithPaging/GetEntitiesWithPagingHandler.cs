using System.Linq.Expressions;
using AutoMapper;
using core.Abstractions;
using Core.Exceptions;
using Core.FilterParamsModels;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;

namespace services.Generic.CQRS.Queries.GetWithPaging;

public class GetEntitiesWithPagingHandler<TEntity, TModel, TFilter>(
    IMapper mapper,
    IGenericRepository<TEntity> repository
) : IRequestHandler<GetEntitiesWithPagingQuery<TEntity, TModel, TFilter>, PaginatedResult<TModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
    where TFilter : BaseFilterParams, IFilterMarker
{
    public async Task<PaginatedResult<TModel>> Handle(
        GetEntitiesWithPagingQuery<TEntity, TModel, TFilter> request,
        CancellationToken cancellationToken
    )
    {
        var query = repository.GetAll().AsNoTracking();

        if (request.Filter != null)
        {
            query = ApplyFilters(query, request.Filter);
        }

        if (!string.IsNullOrEmpty(request.PagingAndSortingParams.OrderBy))
        {
            query = ApplySorting(query, request.PagingAndSortingParams.OrderBy, request.PagingAndSortingParams.SortDir);
        }

        var totalItems = await query.CountAsync();

        var entities = await query
            .Skip((request.PagingAndSortingParams.PageNumber - 1) * request.PagingAndSortingParams.PageSize)
            .Take(request.PagingAndSortingParams.PageSize)
            .ToListAsync();

        var dtoItems = mapper.Map<IEnumerable<TModel>>(entities);

        var paginationInfo = CalculatePaginationInfo(
            totalItems,
            request.PagingAndSortingParams.PageNumber,
            request.PagingAndSortingParams.PageSize
        );

        return new PaginatedResult<TModel> { List = [.. dtoItems], PaginationInfo = paginationInfo };
    }

    private static PagingInfo CalculatePaginationInfo(int totalItems, int currentPage, int pageSize)
    {
        var totalPages = totalItems > 0 ? (int)Math.Ceiling((double)totalItems / pageSize) : 0;
        currentPage = Math.Max(1, Math.Min(currentPage, Math.Max(1, totalPages)));

        return new PagingInfo
        {
            CurrentPage = currentPage,
            PageSize = pageSize,
            TotalItems = totalItems,
        };
    }

    protected virtual IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, TFilter model)
    {
        if (model == null)
            return query;

        var filterProperties = typeof(TFilter)
            .GetProperties()
            .Where(p => p.Name != nameof(BaseFilterParams.Schema))
            .ToList();

        foreach (var prop in filterProperties)
        {
            var value = prop.GetValue(model);
            if (value == null || value is string stringVal && string.IsNullOrWhiteSpace(stringVal))
                continue;

            var entityProp = typeof(TEntity).GetProperty(prop.Name);
            if (entityProp == null)
                continue;

            // Handle string properties with LIKE operator
            if (entityProp.PropertyType == typeof(string) && value is string stringValue)
            {
                query = query.Where(e => EF.Functions.Like(EF.Property<string>(e, prop.Name), $"%{stringValue}%"));
            }
            // Handle exact matches for other types
            else if (GetNonNullableType(entityProp.PropertyType) == GetNonNullableType(prop.PropertyType))
            {
                var parameter = Expression.Parameter(typeof(TEntity), "e");
                var property = Expression.Property(parameter, prop.Name);
                var constant = Expression.Constant(value, entityProp.PropertyType);
                var equal = Expression.Equal(property, constant);
                var lambda = Expression.Lambda<Func<TEntity, bool>>(equal, parameter);
                query = query.Where(lambda);
            }
        }

        return query;
    }

    protected virtual IQueryable<TEntity> ApplySorting(IQueryable<TEntity> query, string orderBy, string sortDir)
    {
        if (string.IsNullOrWhiteSpace(orderBy))
            return query;

        // Validate that the property exists on the entity
        var entityType = typeof(TEntity);
        var property = entityType.GetProperty(orderBy);
        if (property == null)
            throw new BusinessValidationException(ErrorMessages.InvalidSortField);

        var isDescending = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        // Use dynamic LINQ to specify the type arguments explicitly
        var parameter = Expression.Parameter(typeof(TEntity), "e");
        var propertyAccess = Expression.Property(parameter, orderBy);
        var orderByExpression = Expression.Lambda(propertyAccess, parameter);

        var methodName = isDescending ? "OrderByDescending" : "OrderBy";
        var resultExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            new Type[] { typeof(TEntity), property.PropertyType },
            query.Expression,
            Expression.Quote(orderByExpression)
        );

        return query.Provider.CreateQuery<TEntity>(resultExpression);
    }

    protected static Type GetNonNullableType(Type type)
    {
        return Nullable.GetUnderlyingType(type) ?? type;
    }
}
