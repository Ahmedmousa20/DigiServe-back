namespace services.Common.Audit;

public interface IAuditLogService
{
    /// <summary>
    /// Adds one audit row to the scoped DbContext and never saves, so the caller's own
    /// SaveChangesAsync commits the business change and the audit row together.
    /// Returns false, adding nothing, when Before and After are identical.
    /// </summary>
    Task<bool> LogAsync<TSnapshot>(AuditLogRequest<TSnapshot> request, CancellationToken cancellationToken = default)
        where TSnapshot : class;
}
