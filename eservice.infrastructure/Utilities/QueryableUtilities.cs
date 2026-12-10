namespace infra.Utilities;

public static class QueryableUtilities
{
    public static IQueryable<TEntity> Paginate<TEntity>(
        this IQueryable<TEntity> query,
        int pageNumber,
        int pageSize
    ) => query.Skip((pageNumber - 1) * pageSize).Take(pageSize);
}
