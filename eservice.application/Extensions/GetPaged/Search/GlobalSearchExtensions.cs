using System.Linq.Expressions;
using core.Models.SharedModels.Requests.PagedRequest;
using Microsoft.EntityFrameworkCore;

namespace services.Extensions.GetPage.Search;
/// <summary>
/// 🇸🇦 بحث عام باستخدام EF.Functions.Like مع هروب الرموز الخاصة.
/// 🇬🇧 Global search using EF.Functions.Like with special-char escaping.
/// </summary>
public static class GlobalSearchExtensions
{
    /// <summary>
    /// 🇸🇦 يطبق LIKE %term% على مجموعة أعمدة نصية محددة.
    /// 🇬🇧 Applies LIKE %term% over selected string columns.
    /// </summary>
    public static IQueryable<T> ApplyDynamicSearch<T>(
        this IQueryable<T> q,
        GlobalSearchSpec? spec,
        IEnumerable<string>? allowedColumns = null)
    {
        if (spec?.Value is null || spec.Value.Trim().Length == 0 || spec.Columns is null || spec.Columns.Count == 0)
            return q;

        var cols = (allowedColumns is null ? spec.Columns
                                           : spec.Columns.Where(c => allowedColumns.Contains(c, StringComparer.OrdinalIgnoreCase)))
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .Select(c => c.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

        if (cols.Count == 0) return q;

        static string Esc(string s) => s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        var termRaw = spec.Value.Trim();
        if (termRaw.Length > 200) termRaw = termRaw[..200];
        var patternExpr = Expression.Constant($"%{Esc(termRaw)}%");

        var param = Expression.Parameter(typeof(T), "x");
        Expression? orBody = null;

        var like = typeof(DbFunctionsExtensions).GetMethod(
            nameof(DbFunctionsExtensions.Like),
            new[] { typeof(DbFunctions), typeof(string), typeof(string) })!;

        foreach (var col in cols)
        {
            MemberExpression prop;
            try { prop = Expression.PropertyOrField(param, col); }
            catch { continue; }
            if (prop.Type != typeof(string)) continue;

            var coalesce = Expression.Coalesce(prop, Expression.Constant(""));
            var call = Expression.Call(like, Expression.Constant(EF.Functions), coalesce, patternExpr);
            orBody = orBody is null ? call : Expression.OrElse(orBody, call);
        }

        if (orBody is null) return q;
        var lambda = Expression.Lambda<Func<T, bool>>(orBody, param);
        return q.Where(lambda);
    }
}

#region Example Usage
/*
q = q.ApplyDynamicSearch(req.GlobalSearch, allowedColumns: new[] { "FullName", "Email", "Mobile" });
*/
#endregion
