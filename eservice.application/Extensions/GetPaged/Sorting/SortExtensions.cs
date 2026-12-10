using System.Linq.Expressions;
using core.Models.SharedModels.Requests.PagedRequest;

namespace services.Extensions.GetPage.Sorting;
/// <summary>
/// 🇸🇦 فرز ديناميكي بحقل واحد مع قائمة بيضاء اختيارية + فرز افتراضي ثابت.
/// 🇬🇧 Single-field dynamic sorting with optional whitelist + stable default.
/// </summary>
public static class SortExtensions
{
    public static IQueryable<T> ApplySort<T>(
        this IQueryable<T> source,
        SortSpec? sort,
        IEnumerable<string>? allowedSortFields = null,
        string? defaultSortField = null,
        bool defaultDesc = false)
    {
        if (sort is null || string.IsNullOrWhiteSpace(sort.Field))
        {
            if (!string.IsNullOrWhiteSpace(defaultSortField))
                return Order(source, defaultSortField!, defaultDesc);
            return source;
        }

        if (allowedSortFields is not null)
        {
            var allowed = new HashSet<string>(allowedSortFields, StringComparer.OrdinalIgnoreCase);
            if (!allowed.Contains(sort.Field!))
                return source;
        }

        return Order(source, sort.Field!, string.Equals(sort.Dir, "desc", StringComparison.OrdinalIgnoreCase));
    }

    private static IQueryable<T> Order<T>(IQueryable<T> q, string field, bool desc)
    {
        var p = Expression.Parameter(typeof(T), "x");
        MemberExpression prop;
        try { prop = Expression.PropertyOrField(p, field); }
        catch { return q; }

        var lambda = Expression.Lambda(prop, p);
        var method = desc ? "OrderByDescending" : "OrderBy";

        var mi = typeof(Queryable).GetMethods()
            .Where(m => m.Name == method && m.GetParameters().Length == 2)
            .Single()
            .MakeGenericMethod(typeof(T), prop.Type);

        return (IQueryable<T>)mi.Invoke(null, new object[] { q, lambda })!;
    }
}

#region Example Usage
/*
q = q.ApplySort(req.Sort, allowedSortFields: new[] { "CreatedAt", "Name" }, defaultSortField: "CreatedAt");
*/
#endregion
