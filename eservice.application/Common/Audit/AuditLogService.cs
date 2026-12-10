using core.Entities.Audit;
using infra.UserContext;
using Infrastructure.Persistence.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using services.Utilities;

namespace services.Common.Audit;

internal sealed class AuditLogService(ApplicationDBContext context, IUserContext userContext) : IAuditLogService
{
    private const int ChangedFieldsMaxLength = 1000;

    public async Task<bool> LogAsync<TSnapshot>(
        AuditLogRequest<TSnapshot> request,
        CancellationToken cancellationToken = default
    )
        where TSnapshot : class
    {
        var beforeJson = request.Before?.SerializeObject();
        var afterJson = request.After?.SerializeObject();

        if (beforeJson == afterJson)
            return false;

        var log = new AuditLog
        {
            EntityType = request.EntityType,
            EntityId = request.EntityId,
            Action = request.Action,
            Module = request.Module,
            ReferenceNumber = request.ReferenceNumber,
            BeforeJson = beforeJson,
            AfterJson = afterJson,
            ChangedFields = GetChangedFields(beforeJson, afterJson),
            AttachmentDocId = request.AttachmentDocId,
            Notes = request.Notes,
            OccurredAtUtc = DateTime.UtcNow,
        };

        await SetActorAsync(log, cancellationToken);

        context.AuditLogs.Add(log);
        return true;
    }

    // Outside an HTTP request (a scheduled job) there is no actor, so the columns stay null.
    private async Task SetActorAsync(AuditLog log, CancellationToken cancellationToken)
    {
        if (!userContext.IsHttpRequest())
            return;

        log.ActorIp = userContext.RemoteIp.Value;

        var userId = userContext.UserId;
        if (userId.Exist)
            log.ActorUserId = userId.Value;

        var profileId = userContext.ProfileId;
        if (profileId.Exist && profileId.Value > 0)
        {
            log.ActorProfileId = profileId.Value;

            var names = await context
                .UserProfile.AsNoTracking()
                .Where(x => x.Id == profileId.Value)
                .Select(x => new { x.FullNameAr, x.FullNameEn })
                .FirstOrDefaultAsync(cancellationToken);

            log.ActorNameAr = names?.FullNameAr;
            log.ActorNameEn = names?.FullNameEn;
        }

        // List (not array): see the note in UserRepository.ListInternalUsersAsync.
        var roleIds = userContext.RoleIds.Value.ToList();
        if (roleIds.Count > 0)
        {
            var roleNames = await context
                .Roles.AsNoTracking()
                .Where(x => roleIds.Contains(x.Id))
                .Select(x => x.Name)
                .ToListAsync(cancellationToken);

            log.ActorRoles = string.Join(",", roleNames);
        }
    }

    private static string? GetChangedFields(string? beforeJson, string? afterJson)
    {
        var before = beforeJson is null ? new JObject() : JObject.Parse(beforeJson);
        var after = afterJson is null ? new JObject() : JObject.Parse(afterJson);

        var changed = before
            .Properties()
            .Select(x => x.Name)
            .Union(after.Properties().Select(x => x.Name))
            .Where(name => !JToken.DeepEquals(before[name], after[name]));

        var result = string.Join(",", changed);
        return result.Length > ChangedFieldsMaxLength ? result[..ChangedFieldsMaxLength] : result;
    }
}
