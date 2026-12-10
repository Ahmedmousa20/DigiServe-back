using System.Reflection;
using core.Abstractions;
using core.Entities.Services;
using Core.Entities;
using Core.Entities.Auth;
using infra.Repository.Modules.Authentication.UserProfile;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace infra.Persistence.Interceptors;

public sealed class EServiceChangesInterceptor(IServiceProvider serviceProvider) : ISaveChangesInterceptor
{
    private static readonly Dictionary<(Type, string), PropertyInfo?> PropertyCache = new();

    public async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        var context = eventData?.Context;
        if (context == null)
            return result;

        if (context is ApplicationDBContext applicationDbContext && applicationDbContext.SkipAuditInterceptor)
        {
            return result;
        }

        var userProfile = await GetCurrentUserProfileAsync(serviceProvider);
        var userId = userProfile?.Id;

        foreach (var entry in context.ChangeTracker.Entries().ToList())
            HandleEntityState(entry, userId);

        return result;
    }

    private void HandleEntityState(EntityEntry entry, int? userId)
    {
        switch (entry.State)
        {
            case EntityState.Added:
                HandleEntityAdded(entry.Entity, userId);
                break;

            case EntityState.Modified:
                HandleEntityModified(entry.Entity, userId);
                break;

            case EntityState.Deleted:

                if (!SupportSoftDelete(entry.Entity))
                    return;

                HandleEntityDeleted(entry);
                HandleEntityModified(entry.Entity, userId);
                break;
        }
    }

    private void HandleEntityAdded(object entity, int? userId)
    {
        SetProperty(entity, nameof(TransactionEntityBase.CreationDate), DateTime.UtcNow);
        if (userId != null && entity is not ServicesCalenderLog { CreationUserId: not null })
            SetProperty(entity, nameof(TransactionEntityBase.CreationUserId), userId);
    }

    private void HandleEntityModified(object entity, int? userId)
    {
        SetProperty(entity, nameof(TransactionEntityBase.LastUpdateDate), DateTime.UtcNow);
        if (userId != null)
            SetProperty(entity, nameof(TransactionEntityBase.LastUpdateUserId), userId);
    }

    private void HandleEntityDeleted(EntityEntry entry)
    {
        entry.State = EntityState.Modified;
        SetProperty(entry.Entity, nameof(IActivatable.IsActive), false);
    }

    private void SetProperty(object entity, string propertyName, object? value)
    {
        var type = entity.GetType();
        var prop = GetProperty(type, propertyName);
        if (prop != null && prop.CanWrite)
            prop.SetValue(entity, value);
    }

    private bool SupportSoftDelete(object entity)
    {
        var type = entity.GetType();
        var prop = type.GetProperty(
            nameof(IActivatable.IsActive),
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
        );
        return prop != null;
    }

    private PropertyInfo? GetProperty(Type type, string propertyName)
    {
        var key = (type, propertyName);

        if (PropertyCache.TryGetValue(key, out var cachedProp))
            return cachedProp;

        var prop = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        if (prop != null && prop.CanWrite)
            PropertyCache[key] = prop;

        return prop;
    }

    private async Task<UserProfile?> GetCurrentUserProfileAsync(IServiceProvider provider)
    {
        var userContext = provider.GetRequiredService<IUserContext>();
        if (!userContext.IsHttpRequest() || !userContext.IsAuthenticated())
            return null;

        var userProfileRepository = provider.GetRequiredService<IUserProfileRepository>();
        return await userProfileRepository.FindByConditionAsync(x => x.FkUserId == userContext.UserId.Value, default);
    }
}
