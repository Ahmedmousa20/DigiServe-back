using System.Linq.Expressions;
using AutoMapper;
using core.Abstractions;
using Core.Exceptions;
using Core.FilterParamsModels;
using Core.Models.Generic;
using Infrastructure.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Services.Error;
using Services.Generic;

namespace services.Generic.CQRS.Queries.Lookup;

public class LookupQueryHandler<TEntity, TModel>(
    IGenericRepository<TEntity> repository,
    IMapper mapper,
    IGenericService<TEntity, TModel, IGenericRepository<TEntity>, BaseFilterParams> service
) : IRequestHandler<LookupQuery<TEntity, TModel>, IEnumerable<BaseLookupModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<IEnumerable<BaseLookupModel>> Handle(
        LookupQuery<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        return await GetAllAsCustomModelAsync();
    }

    async Task<IEnumerable<BaseLookupModel>> GetAllAsCustomModelAsync(
        BaseLookupModel model = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, BaseLookupModel>> projectionFunc = null
    )
    {
        try
        {
            var query = repository.GetAll().AsNoTracking();

            // Apply includes for joins
            if (includeFunc != null)
            {
                query = includeFunc(query);
            }

            // Apply filters
            if (model != null)
            {
                query = ApplyFilters(query, model);
            }

            // If projection function is provided, use it
            if (projectionFunc != null)
            {
                return await query.Select(projectionFunc).ToListAsync();
            }
            // Default behavior - direct entity to TReturnModel mapping using AutoMapper
            else
            {
                var entities = await query.ToListAsync();
                return mapper.Map<IEnumerable<BaseLookupModel>>(entities);
            }
        }
        catch (CustomException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ExternalServiceException(ErrorMessages.ServiceUnavailable, ex);
        }
    }

    protected virtual IQueryable<TEntity> ApplyFilters(
        IQueryable<TEntity> query,
        BaseLookupModel model
    )
    {
        if (model == null)
            return query;

        var filterProperties = typeof(BaseLookupModel)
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
                query = query.Where(e =>
                    EF.Functions.Like(EF.Property<string>(e, prop.Name), $"%{stringValue}%")
                );
            }
            // Handle exact matches for other types
            else if (
                GetNonNullableType(entityProp.PropertyType) == GetNonNullableType(prop.PropertyType)
            )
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

    protected static Type GetNonNullableType(Type type)
    {
        return Nullable.GetUnderlyingType(type) ?? type;
    }
}
