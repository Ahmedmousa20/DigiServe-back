using System.Data;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using AutoMapper;
using Core.Exceptions;
using Core.FilterParamsModels;
using Core.Models.Generic;
using Core.SharedModels.Response;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Services.Error;
using Services.Helper.ConnectionSP;

namespace Services.Generic;

public class GenericService<TEntity, TDto, TRepository, TFilter> : IGenericService<TEntity, TDto, TRepository, TFilter>
    where TEntity : class
    where TDto : class
    where TFilter : BaseFilterParams
    where TRepository : IGenericRepository<TEntity>
{
    protected readonly TRepository _repository;
    protected readonly IMapper _mapper;

    public GenericService(TRepository repository, IMapper mapper)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    #region Stored Procedure Methods

    public virtual string GetAllWithPaging(PagingAndSortingParams pagingAndSortingParams, TFilter model)
    {
        try
        {
            // ValidatePagingParams(pagingAndSortingParams);

            var parameters = BuildStoredProcedureParameters(pagingAndSortingParams, model);
            var procedureName = BuildStoredProcedureName(model?.Schema, typeof(TEntity).Name);

            var result = ConnectionSP.ExcuteStoreProcedure(procedureName, parameters);

            return JsonConvert.SerializeObject(
                result,
                new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() }
            );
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

    #endregion

    #region Stored Procedure Methods

    public virtual string GetAllWithByIdsSplitedbyComma(TFilter model)
    {
        try
        {
            // ValidatePagingParams(pagingAndSortingParams);

            var parameters = BuildStoredProcedureParametersForGetIdsSplited(model);
            var procedureName = BuildStoredProcedureNameForSplited(model?.Schema);

            var result = ConnectionSP.ExcuteStoreProcedure(procedureName, parameters);

            return JsonConvert.SerializeObject(
                result,
                new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() }
            );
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

    #endregion

    #region CRUD Operations
    public virtual async Task<PaginatedResult<TDto>> GetAllWithPagingAsync(
        PagingAndSortingParams pagingAndSortingParams,
        TFilter model
    )
    {
        try
        {
            var query = _repository.GetAll().AsNoTracking();

            if (model != null)
            {
                query = ApplyFilters(query, model);
            }

            if (!string.IsNullOrEmpty(pagingAndSortingParams.OrderBy))
            {
                query = ApplySorting(query, pagingAndSortingParams.OrderBy, pagingAndSortingParams.SortDir);
            }

            var totalItems = await query.CountAsync();

            var entities = await query
                .Skip((pagingAndSortingParams.PageNumber - 1) * pagingAndSortingParams.PageSize)
                .Take(pagingAndSortingParams.PageSize)
                .ToListAsync();

            var dtoItems = ConvertToDto(entities);
            var paginationInfo = CalculatePaginationInfo(
                totalItems,
                pagingAndSortingParams.PageNumber,
                pagingAndSortingParams.PageSize
            );

            return new PaginatedResult<TDto> { List = [.. dtoItems], PaginationInfo = paginationInfo };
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

    public virtual async Task<PaginatedResult<TProjection>> GetAllWithPagingAndProjectionAsync<TProjection>(
        PagingAndSortingParams pagingAndSortingParams,
        TFilter model,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, TProjection>> projectionFunc = null
    )
        where TProjection : class
    {
        try
        {
            var query = _repository.GetAll().AsNoTracking();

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

            // Apply sorting
            if (!string.IsNullOrEmpty(pagingAndSortingParams.OrderBy))
            {
                query = ApplySorting(query, pagingAndSortingParams.OrderBy, pagingAndSortingParams.SortDir);
            }

            var totalItems = await query.CountAsync();

            // Apply pagination and projection
            IEnumerable<TProjection> projectedItems;

            if (projectionFunc != null)
            {
                projectedItems = await query
                    .Skip((pagingAndSortingParams.PageNumber - 1) * pagingAndSortingParams.PageSize)
                    .Take(pagingAndSortingParams.PageSize)
                    .Select(projectionFunc)
                    .ToListAsync();
            }
            else
            {
                var entities = await query
                    .Skip((pagingAndSortingParams.PageNumber - 1) * pagingAndSortingParams.PageSize)
                    .Take(pagingAndSortingParams.PageSize)
                    .ToListAsync();

                projectedItems = _mapper.Map<IEnumerable<TProjection>>(entities);
            }

            var paginationInfo = CalculatePaginationInfo(
                totalItems,
                pagingAndSortingParams.PageNumber,
                pagingAndSortingParams.PageSize
            );

            return new PaginatedResult<TProjection> { List = projectedItems.ToList(), PaginationInfo = paginationInfo };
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

    public virtual async Task<IEnumerable<TReturnModel>> GetAllAsCustomModelAsync<TReturnModel>(
        TFilter model = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, TReturnModel>> projectionFunc = null
    )
        where TReturnModel : class
    {
        try
        {
            var query = _repository.GetAll().AsNoTracking();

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
                return _mapper.Map<IEnumerable<TReturnModel>>(entities);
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

    public virtual async Task<IEnumerable<BaseLookupModel>> GetAllAsLookupAsync(
        TFilter model = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>> includeFunc = null,
        Expression<Func<TEntity, BaseLookupModel>> projectionFunc = null
    )
    {
        return await GetAllAsCustomModelAsync(model, includeFunc, projectionFunc);
    }

    public virtual async Task<IEnumerable<TDto>> GetAllAsync()
    {
        try
        {
            var entities = await _repository.GetAllAsync();
            return ConvertToDto(entities);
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

    public virtual async Task<TDto> GetByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
                throw new BusinessValidationException(ErrorMessages.InvalidId);

            var entity = await _repository.GetByIdAsync(id);

            if (entity == null)
                throw new NotFoundException(ErrorMessages.NotFound);

            return ConvertToDto(entity);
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

    public virtual async Task<TDto> GetByIdAsyncForStringKeys(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new BusinessValidationException(ErrorMessages.InvalidId);

            var entity = await _repository.GetByIdAsyncForStringKeys(id);

            if (entity == null)
                throw new NotFoundException(ErrorMessages.NotFound);

            return ConvertToDto(entity);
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

    public virtual async Task<TDto> AddAsync(TDto dto)
    {
        try
        {
            if (dto == null)
                throw new BusinessValidationException(ErrorMessages.InvalidInput);

            await ValidateEntityForCreation(dto);

            var entity = ConvertToEntity(dto);
            var createdEntity = await _repository.AddAsync(entity);

            return ConvertToDto(createdEntity);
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

    public virtual async Task<TDto> UpdateAsync(TDto dto)
    {
        try
        {
            if (dto == null)
                throw new BusinessValidationException(ErrorMessages.InvalidInput);

            // Get the ID from the DTO
            var entityId = GetEntityId(dto);
            if (entityId == null)
                throw new BusinessValidationException(ErrorMessages.InvalidId);
            var entityVersion = GetEntityVersion(dto);
            if (entityVersion == null)
                throw new BusinessValidationException(ErrorMessages.RequiredVersion);

            // Fetch existing entity from database
            var existingEntity = await GetExistingEntityById(entityId);
            if (existingEntity == null)
                throw new NotFoundException(ErrorMessages.NotFound);

            await ValidateEntityForUpdate(dto, existingEntity);

            // Update only the fields that are provided in the DTO
            UpdateEntityFromDto(existingEntity, dto);
            // Set original concurrency token value (assumes Version is in DTO and copied to existingEntity)
            var versionProperty = existingEntity.GetType().GetProperty("ConcurrencyUpdateVersion");
            if (versionProperty != null)
            {
                var dtoVersionProp = dto.GetType().GetProperty("ConcurrencyUpdateVersion");
                var versionValue = dtoVersionProp?.GetValue(dto);

                if (versionValue != null)
                {
                    _repository.Entry(existingEntity).Property("ConcurrencyUpdateVersion").OriginalValue = versionValue;
                }
            }

            _repository.Update(existingEntity);

            // await _repository.SaveChangesAsync();

            return ConvertToDto(existingEntity);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException(ErrorMessages.RecordModifiedByAnotherUser);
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

    public virtual async Task DeleteAsync(int id)
    {
        try
        {
            if (id <= 0)
                throw new BusinessValidationException(ErrorMessages.InvalidId);

            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new NotFoundException(ErrorMessages.NotFound);

            await ValidateEntityForDeletion(entity);

            _repository.Remove(entity);
            // await _repository.SaveChangesAsync();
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

    public virtual async Task DeleteAsync(string id)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new BusinessValidationException(ErrorMessages.InvalidId);

            var entity = await _repository.GetByIdAsyncForStringKeys(id);
            if (entity == null)
                throw new NotFoundException(ErrorMessages.NotFound);

            await ValidateEntityForDeletion(entity);

            _repository.Remove(entity);
            //await _repository.SaveChangesAsync();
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

    #endregion

    #region Bulk Operations

    public virtual async Task<IEnumerable<TDto>> AddRangeAsync(IEnumerable<TDto> dtos)
    {
        try
        {
            if (dtos == null || !dtos.Any())
                throw new BusinessValidationException(ErrorMessages.InvalidInput);

            var entities = dtos.Select(ConvertToEntity).ToList();

            foreach (var dto in dtos)
            {
                await ValidateEntityForCreation(dto);
            }

            var createdEntities = await _repository.AddRangeAsync(entities);
            return ConvertToDto(createdEntities);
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

    public virtual async Task<IEnumerable<TDto>> UpdateRangeAsync(IEnumerable<TDto> dtos)
    {
        try
        {
            if (dtos == null || !dtos.Any())
                throw new BusinessValidationException(ErrorMessages.InvalidInput);

            var entities = new List<TEntity>();

            foreach (var dto in dtos)
            {
                var entityId = GetEntityId(dto);
                if (entityId == null)
                    throw new BusinessValidationException(ErrorMessages.InvalidId);

                var existingEntity = await GetExistingEntityById(entityId);
                if (existingEntity == null)
                    throw new NotFoundException(ErrorMessages.NotFound);

                await ValidateEntityForUpdate(dto, existingEntity);
                UpdateEntityFromDto(existingEntity, dto);
                entities.Add(existingEntity);
            }

            var updatedEntities = await _repository.UpdateRange(entities);
            return ConvertToDto(updatedEntities);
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

    #endregion

    #region Protected Virtual Methods - Override in Derived Classes

    protected virtual TDto ConvertToDto(TEntity entity)
    {
        if (entity == null)
            return null;
        return _mapper.Map<TDto>(entity);
    }

    protected virtual IEnumerable<TDto> ConvertToDto(IEnumerable<TEntity> entities)
    {
        if (entities == null)
            return Enumerable.Empty<TDto>();

        return _mapper.Map<IEnumerable<TDto>>(entities);
    }

    protected virtual TEntity ConvertToEntity(TDto dto)
    {
        if (dto == null)
            return null;
        return _mapper.Map<TEntity>(dto);
    }

    protected virtual void UpdateEntityFromDto(TEntity entity, TDto dto)
    {
        if (entity == null || dto == null)
            return;

        // Use AutoMapper's Map method to update existing entity
        // This will only update properties that exist in the DTO
        _mapper.Map(dto, entity);
    }

    protected virtual async Task ValidateEntityForCreation(TDto dto)
    {
        // Override in derived classes for entity-specific validation
        await Task.CompletedTask;
    }

    protected virtual async Task ValidateEntityForUpdate(TDto dto, TEntity existingEntity)
    {
        // Override in derived classes for entity-specific validation
        await Task.CompletedTask;
    }

    protected virtual async Task ValidateEntityForDeletion(TEntity entity)
    {
        // Override in derived classes for entity-specific validation
        await Task.CompletedTask;
    }

    protected virtual object GetEntityId(TDto dto)
    {
        // Try to get ID property using reflection
        var idProperty = typeof(TDto).GetProperty("Id");
        if (idProperty != null)
        {
            return idProperty.GetValue(dto);
        }

        // Override in derived classes for custom ID extraction logic
        return null;
    }

    protected virtual object GetEntityVersion(TDto dto)
    {
        // Try to get ID property using reflection
        var idProperty = typeof(TDto).GetProperty("ConcurrencyUpdateVersion");
        if (idProperty != null)
        {
            return idProperty.GetValue(dto);
        }

        // Override in derived classes for custom ID extraction logic
        return null;
    }

    protected virtual async Task<TEntity> GetExistingEntityById(object id)
    {
        // Try both int and string ID types
        if (id is int intId)
        {
            return await _repository.GetByIdAsync(intId);
        }
        else if (id is string stringId)
        {
            return await _repository.GetByIdAsyncForStringKeys(stringId);
        }

        return null;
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

    protected static Type GetNonNullableType(Type type)
    {
        return Nullable.GetUnderlyingType(type) ?? type;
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

        try
        {
            return query.OrderBy($"{orderBy} {(isDescending ? "descending" : "ascending")}");
        }
        catch (Exception ex)
        {
            throw new BusinessValidationException(ErrorMessages.InvalidSortField, ex);
        }
    }

    #endregion

    #region Private Helper Methods

    private static void ValidatePagingParams(PagingAndSortingParams pagingParams)
    {
        if (pagingParams == null)
            throw new BusinessValidationException(ErrorMessages.InvalidPagingParams);

        if (pagingParams.PageNumber <= 0)
            throw new BusinessValidationException(ErrorMessages.InvalidPageNumber);

        if (pagingParams.PageSize <= 0 || pagingParams.PageSize > 1000) // Max page size limit
            throw new BusinessValidationException(ErrorMessages.InvalidPageSize);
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

    private Dictionary<string, object> BuildStoredProcedureParameters(
        PagingAndSortingParams pagingParams,
        TFilter model
    )
    {
        var parameters = new Dictionary<string, object>
        {
            ["@PageNumber"] = pagingParams.PageNumber,
            ["@PageSize"] = pagingParams.PageSize,
        };

        if (!string.IsNullOrWhiteSpace(pagingParams.OrderBy))
            parameters["@OrderBy"] = pagingParams.OrderBy;

        if (!string.IsNullOrWhiteSpace(pagingParams.SortDir))
            parameters["@SortDir"] = pagingParams.SortDir;

        if (model != null)
        {
            var filterParams = ConvertObjectToDictionary<object>(model);
            foreach (var entry in filterParams)
            {
                if (entry.Value != null && entry.Key != "Schema")
                    parameters[$"@{entry.Key}"] = entry.Value;
            }
        }

        return parameters;
    }

    private Dictionary<string, object> BuildStoredProcedureParametersForGetIdsSplited(TFilter model)
    {
        var parameters = new Dictionary<string, object> { };

        if (model != null)
        {
            var filterParams = ConvertObjectToDictionary<object>(model);
            foreach (var entry in filterParams)
            {
                if (entry.Value != null && entry.Key != "Schema")
                    parameters[$"@{entry.Key}"] = entry.Value;
            }
        }

        return parameters;
    }

    private static string BuildStoredProcedureName(string schema, string entityName)
    {
        var schemaPrefix = !string.IsNullOrWhiteSpace(schema) ? $"{schema}_" : "";
        return $"{schemaPrefix}{entityName}_GetAll{entityName}";
    }

    private static string BuildStoredProcedureNameForSplited(string SpName)
    {
        return SpName;
    }

    private Dictionary<string, TValue> ConvertObjectToDictionary<TValue>(object obj)
    {
        if (obj == null)
            return new Dictionary<string, TValue>();

        try
        {
            var json = JsonConvert.SerializeObject(obj);
            return JsonConvert.DeserializeObject<Dictionary<string, TValue>>(json) ?? new Dictionary<string, TValue>();
        }
        catch (Exception ex)
        {
            throw new ExternalServiceException(ErrorMessages.SerializationError, ex);
        }
    }

    #endregion

    #region Legacy Helper Methods - Keep for Backward Compatibility

    protected Dictionary<string, object> GetParamsForSP(
        PagingAndSortingParams pagingAndSortingParams,
        BaseFilterParams filterParams
    )
    {
        return BuildStoredProcedureParameters(pagingAndSortingParams, filterParams as TFilter);
    }

    protected Dictionary<string, object> GetParamsForSP(BaseFilterParams filterParams)
    {
        var parameters = new Dictionary<string, object>();

        if (filterParams != null)
        {
            var filterParamDict = ConvertObjectToDictionary<object>(filterParams);
            foreach (var entry in filterParamDict)
            {
                if (entry.Value != null && entry.Key != "Schema")
                    parameters[$"@{entry.Key}"] = entry.Value;
            }
        }

        return parameters;
    }

    #endregion
}
